using DungeonRunner.Core;
using UnityEngine;

namespace DungeonRunner.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class RunnerController : MonoBehaviour
    {
        [Header("Forward Motion")]
        [SerializeField] private float baseForwardSpeed = 9f;
        [SerializeField] private float laneWidth = 2.6f;
        [SerializeField] private float laneChangeSpeed = 16f;

        [Header("Jumping and Sliding")]
        [SerializeField] private float jumpVelocity = 9f;
        [SerializeField] private float gravity = -28f;
        [SerializeField] private float slideDuration = 0.65f;
        [SerializeField] private float slideHeightMultiplier = 0.5f;

        [Header("Touch")]
        [SerializeField] private float minSwipeDistance = 55f;

        private CharacterController controller;
        private int targetLane;
        private float verticalVelocity;
        private Vector2 touchStart;
        private bool touchTracking;
        private float slideTimer;
        private float standingHeight;
        private Vector3 standingCenter;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = controller.height;
            standingCenter = controller.center;
        }

        private void Start()
        {
            GameSession.Instance?.RegisterPlayer(transform);
            GameSession.Instance?.StartRun();
        }

        private void Update()
        {
            if (GameSession.Instance != null && GameSession.Instance.State != GameState.Running)
            {
                return;
            }

            ReadKeyboardInput();
            ReadTouchInput();
            UpdateSlide();
            MoveRunner();
        }

        public void HitHazard()
        {
            GameSession.Instance?.EndRun();
        }

        private void MoveRunner()
        {
            var speed = GameSession.Instance != null
                ? GameSession.Instance.GetSpeed(baseForwardSpeed)
                : baseForwardSpeed;

            var targetX = targetLane * laneWidth;
            var xDelta = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime) - transform.position.x;

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            verticalVelocity += gravity * Time.deltaTime;

            var motion = new Vector3(xDelta, verticalVelocity * Time.deltaTime, speed * Time.deltaTime);
            controller.Move(motion);
        }

        private void ReadKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            {
                ChangeLane(-1);
            }

            if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            {
                ChangeLane(1);
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                Jump();
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                Slide();
            }
        }

        private void ReadTouchInput()
        {
            if (Input.touchCount <= 0)
            {
                return;
            }

            var touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchTracking = true;
                touchStart = touch.position;
                return;
            }

            if (!touchTracking || touch.phase != TouchPhase.Ended)
            {
                return;
            }

            touchTracking = false;
            var delta = touch.position - touchStart;

            if (delta.magnitude < minSwipeDistance)
            {
                return;
            }

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                ChangeLane(delta.x > 0f ? 1 : -1);
            }
            else if (delta.y > 0f)
            {
                Jump();
            }
            else
            {
                Slide();
            }
        }

        private void ChangeLane(int direction)
        {
            targetLane = Mathf.Clamp(targetLane + direction, -1, 1);
        }

        private void Jump()
        {
            if (controller.isGrounded)
            {
                verticalVelocity = jumpVelocity;
            }
        }

        private void Slide()
        {
            if (!controller.isGrounded)
            {
                return;
            }

            slideTimer = slideDuration;
            controller.height = standingHeight * slideHeightMultiplier;
            var heightDelta = standingHeight - controller.height;
            controller.center = standingCenter - Vector3.up * (heightDelta * 0.5f);
        }

        private void UpdateSlide()
        {
            if (slideTimer <= 0f)
            {
                return;
            }

            slideTimer -= Time.deltaTime;
            if (slideTimer > 0f)
            {
                return;
            }

            controller.height = standingHeight;
            controller.center = standingCenter;
        }
    }
}
