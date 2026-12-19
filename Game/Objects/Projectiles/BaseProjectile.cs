using System;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Projectiles
{
    public abstract class BaseProjectile : MonoBehaviour, IPrefab
    {
        protected Entity entity;
        protected EnvironmentController ec;
        protected object launcher;
        protected bool flying;
        public Entity Entity => this.entity;
        public bool Flying => this.flying;
        [SerializeField]
        protected float speed = 50f;
        protected bool usesGravity;
        [SerializeField]
        protected float gravity = 25f;
        protected float startHeight = 6f;
        protected float height;
        protected float verticalVelocity;
        protected bool isAirborne;
        protected Vector3 launchDir;
        protected bool hasLanded;

        private void Awake()
        {
            entity = GetComponent<Entity>();
            VirtualAwake();
        }

        protected virtual void VirtualAwake()
        {

        }

        public void Launch(Vector3 dir)
        {
            BeginThrow(dir);
            SetFlying(true);
        }

        public void SetFlying(bool flying)
        {
            this.flying = flying;
        }

        protected virtual void BeginThrow(Vector3 direction)
        {
            if (direction.sqrMagnitude <= 0.001f)
            {
                direction = transform.forward;
            }

            direction.Normalize();
            transform.forward = direction;
            Vector3 horizontalDir = new(direction.x, 0f, direction.z);
            if (horizontalDir.sqrMagnitude > 0.001f)
            {
                horizontalDir.Normalize();
            }
            height = startHeight;
            verticalVelocity = direction.y * speed;
            isAirborne = usesGravity;
            entity.SetGrounded(false);
            entity.SetHeight(height);
            launchDir = horizontalDir;
        }

        protected virtual void UpdateFlight(float deltaTime)
        {
            verticalVelocity -= gravity * deltaTime;
            height += verticalVelocity * deltaTime;

            if (height <= 0f)
            {
                height = 0f;
                verticalVelocity = 0f;
                isAirborne = false;
                hasLanded = true;
                flying = false;
                entity.SetHeight(height);
                entity.SetGrounded(true);
                entity.UpdateInternalMovement(Vector3.zero);
                OnLanded();
                return;
            }

            entity.SetHeight(height);
        }

        public virtual void Initialize(EnvironmentController ec, Vector3 position, object launcher)
        {
            this.ec = ec;
            this.launcher = launcher;
            entity.Initialize(ec, position);
            entity.OnEntityMoveInitialCollision += OnEntityMoveCollision;
        }

        private void Update()
        {
            VirtualUpdate();
        }

        protected virtual void VirtualUpdate()
        {
            if (!flying) return;
            float deltaTime = Time.deltaTime * ec.EnvironmentTimeScale;
            if (usesGravity && isAirborne)
            {
                entity.UpdateInternalMovement(launchDir * speed * ec.EnvironmentTimeScale);
                UpdateFlight(deltaTime);
            }
        }

        protected virtual void OnEntityMoveCollision(RaycastHit hit)
        {

        }

        protected virtual void OnDestroy()
        {
            entity?.OnEntityMoveInitialCollision -= OnEntityMoveCollision;
        }

        public virtual void InitializePrefab(int variant)
        {
        }

        public virtual void OnLanded()
        {
            if (gameObject != null)
            Destroy(gameObject);
        }
    }
}
