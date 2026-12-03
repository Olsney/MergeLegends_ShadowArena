using System.Linq;
using Code.StaticData;
using Code.Units.Animation;
using Code.Units.Audio;
using UnityEngine;

namespace Code.Units.Attack
{
    public class MeleeAttacker : MonoBehaviour, IAttacker
    {
        private const float HitRadius = 0.50f;
        
        private UnitAnimator _animator;
        private AnimationEventsReader _animationEventsReader;
        private UnitNavmeshAgentMover _navmeshAgentMover;
        private UnitDeath _unitDeath;
        private MeleeAttackSound _meleeAttackSound;

        private Collider[] _hits = new Collider[1];
        private int _layerMask;
        private float _damage;
        private float _attackCooldown;
        private float _currentAttackCooldown;
        private bool _isActive;
        
        public bool IsAttacking { get; private set; }

        private void Awake()
        {
            _animationEventsReader = GetComponentInParent<AnimationEventsReader>();
            _animator = GetComponentInParent<UnitAnimator>();
            _navmeshAgentMover = GetComponentInParent<UnitNavmeshAgentMover>();
            _unitDeath = GetComponentInParent<UnitDeath>();
        }

        private void OnEnable()
        {
            _animationEventsReader.Attacked += OnAttacked;
            _animationEventsReader.AttackEnded += OnAttackEnded;
            _navmeshAgentMover.TargetReached += OnTargetReached;
            _unitDeath.Died += OnDied;
        }

        private void OnDisable()
        {
            _animationEventsReader.Attacked -= OnAttacked;
            _animationEventsReader.AttackEnded -= OnAttackEnded;
            _navmeshAgentMover.TargetReached -= OnTargetReached;
            _unitDeath.Died -= OnDied;
        }

        private void Update()
        {
            if (_isActive == false)
                return;

            UpdateCooldown();
        }

        public void Init(float damage, float cooldown, LayerMaskTypeId targetLayerMask,
            MeleeAttackSound meleeAttackSound)
        {
            _damage = damage;
            _attackCooldown = cooldown;
            _layerMask = 1 << (int)targetLayerMask;
            _meleeAttackSound = meleeAttackSound;
        }

        public void StartAttacking()
            => _isActive = true;

        private void OnDied()
            => _isActive = false;

        private void OnAttacked()
        {
            if (CanHit(out Collider hit))
            {
                hit.transform.GetComponent<IHealth>().TakeDamage(_damage);
                _meleeAttackSound.PlayHitSound();
            }
        }

        private void OnAttackEnded()
        {
            _currentAttackCooldown = _attackCooldown;
            IsAttacking = false;
        }

        private void OnTargetReached()
        {
            if (CanAttack() == false)
                return;

            _animator.PlayAttack();
            IsAttacking = true;
        }

        private bool CanHit(out Collider hit)
        {
            int hitAmount = Physics.OverlapSphereNonAlloc(transform.position, HitRadius, _hits, _layerMask);

            hit = _hits.FirstOrDefault();

            return hitAmount > 0;
        }

        private void UpdateCooldown()
        {
            if (_currentAttackCooldown > 0f)
                _currentAttackCooldown -= Time.deltaTime;
        }

        private bool CanAttack() =>
            IsAttacking == false && _currentAttackCooldown <= 0f;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, HitRadius);
        }
    }
}