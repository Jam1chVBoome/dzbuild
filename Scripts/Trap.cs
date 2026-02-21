using System.Collections.Generic;
using UnityEngine;

public enum TrapMovementType
{
    None,
    Linear,
    PingPong,
    Circular,
    Path
}

public enum TrapRotationType
{
    None,
    Continuous,
    PingPong,
    LookAtTarget
}

public enum TrapDamageType
{
    None,
    OnContact,
    Periodic,
    InstantKill
}

public enum TrapCollisionMode
{
    Trigger,
    Collision,
    Both
}

[RequireComponent(typeof(Collider))]
public class Trap : MonoBehaviour
{
    [Header("General")]
    public string trapName = "Trap";
    public bool isActive = true;
    
    [Header("Movement Settings")]
    public TrapMovementType movementType = TrapMovementType.None;
    public float moveSpeed = 3f;
    public float moveDistance = 5f;
    public Vector3 moveDirection = Vector3.forward;
    public bool smoothMovement = true;
    public AnimationCurve movementCurve = AnimationCurve.Linear(0, 0, 1, 1);
    
    [Header("Path Movement (for Path type)")]
    public Transform[] pathPoints;
    public bool loopPath = true;
    public bool reverseAtEnd = true;
    
    [Header("Rotation Settings")]
    public TrapRotationType rotationType = TrapRotationType.None;
    public Vector3 rotationAxis = Vector3.up;
    public float rotationSpeed = 90f;
    public float rotationAngle = 360f;
    public Transform lookAtTarget;
    
    [Header("Damage Settings")]
    public TrapDamageType damageType = TrapDamageType.None;
    public float damageAmount = 30f;
    public float damageInterval = 1f;
    public float damageCooldown = 0.5f;
    public bool useGlobalCooldown = true;
    public string[] targetTags = { "Player" };
    
    [Header("Collision Settings")]
    public TrapCollisionMode collisionMode = TrapCollisionMode.Trigger;
    public bool requireCollider = true;
    
    [Header("Visual Effects")]
    public bool showGizmos = true;
    public Color gizmoColor = Color.red;
    public ParticleSystem activationEffect;
    public ParticleSystem damageEffect;
    public AudioClip activationSound;
    public AudioClip damageSound;
    
    [Header("Timing")]
    public float activationDelay = 0f;
    public float activeDuration = -1f;
    public float inactiveDuration = 0f;
    public bool startActive = true;
    
    private Vector3 startPosition;
    private Quaternion startRotation;
    private float movementProgress = 0f;
    private bool movingForward = true;
    private int currentPathIndex = 0;
    private float nextDamageTime = 0f;
    private float nextToggleTime = 0f;
    private Dictionary<GameObject, float> objectDamageTimers = new Dictionary<GameObject, float>();
    
    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        
        if (activationDelay > 0)
        {
            isActive = false;
            Invoke(nameof(Activate), activationDelay);
        }
        else
        {
            isActive = startActive;
        }
        
        SetupCollider();
    }
    
    void Update()
    {
        if (!isActive) return;
        
        HandleToggleTiming();
        HandleMovement();
        HandleRotation();
    }
    
    void SetupCollider()
    {
        if (requireCollider && GetComponent<Collider>() == null)
        {
            gameObject.AddComponent<BoxCollider>().isTrigger = (collisionMode == TrapCollisionMode.Trigger);
        }
        
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = (collisionMode == TrapCollisionMode.Trigger || collisionMode == TrapCollisionMode.Both);
        }
    }
    
    void Activate()
    {
        isActive = true;
        if (activationEffect != null)
            activationEffect.Play();
        if (activationSound != null)
            AudioSource.PlayClipAtPoint(activationSound, transform.position);
    }
    
    void HandleToggleTiming()
    {
        if (activeDuration <= 0 && inactiveDuration <= 0) return;
        
        if (Time.time >= nextToggleTime)
        {
            if (isActive && inactiveDuration > 0)
            {
                isActive = false;
                nextToggleTime = Time.time + inactiveDuration;
            }
            else if (!isActive && activeDuration > 0)
            {
                isActive = true;
                nextToggleTime = Time.time + activeDuration;
            }
        }
    }
    
    void HandleMovement()
    {
        switch (movementType)
        {
            case TrapMovementType.Linear:
                MoveLinear();
                break;
            case TrapMovementType.PingPong:
                MovePingPong();
                break;
            case TrapMovementType.Circular:
                MoveCircular();
                break;
            case TrapMovementType.Path:
                MoveAlongPath();
                break;
        }
    }
    
    void MoveLinear()
    {
        Vector3 targetPosition = startPosition + moveDirection.normalized * moveDistance;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            startPosition = transform.position;
        }
    }
    
    void MovePingPong()
    {
        Vector3 targetPosition = movingForward 
            ? startPosition + moveDirection.normalized * moveDistance 
            : startPosition;
            
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            movingForward = !movingForward;
        }
    }
    
    void MoveCircular()
    {
        float angle = Time.time * moveSpeed;
        float radius = moveDistance;
        Vector3 offset = new Vector3(
            Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
            0,
            Mathf.Sin(angle * Mathf.Deg2Rad) * radius
        );
        transform.position = startPosition + offset;
    }
    
    void MoveAlongPath()
    {
        if (pathPoints == null || pathPoints.Length < 2) return;
        
        Transform targetPoint = pathPoints[currentPathIndex];
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, moveSpeed * Time.deltaTime);
        
        if (Vector3.Distance(transform.position, targetPoint.position) < 0.1f)
        {
            if (movingForward)
            {
                currentPathIndex++;
                if (currentPathIndex >= pathPoints.Length)
                {
                    if (reverseAtEnd)
                    {
                        movingForward = false;
                        currentPathIndex = pathPoints.Length - 2;
                    }
                    else if (loopPath)
                    {
                        currentPathIndex = 0;
                    }
                }
            }
            else
            {
                currentPathIndex--;
                if (currentPathIndex < 0)
                {
                    movingForward = true;
                    currentPathIndex = 1;
                }
            }
        }
    }
    
    void HandleRotation()
    {
        switch (rotationType)
        {
            case TrapRotationType.Continuous:
                transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
                break;
            case TrapRotationType.PingPong:
                float angle = Mathf.PingPong(Time.time * rotationSpeed, rotationAngle);
                transform.rotation = startRotation * Quaternion.Euler(rotationAxis * angle);
                break;
            case TrapRotationType.LookAtTarget:
                if (lookAtTarget != null)
                {
                    transform.LookAt(lookAtTarget);
                }
                break;
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (!isActive) return;
        if (!IsValidTarget(other.gameObject)) return;
        
        if (damageType == TrapDamageType.OnContact)
        {
            ApplyDamage(other.gameObject);
        }
        else if (damageType == TrapDamageType.InstantKill)
        {
            ApplyInstantKill(other.gameObject);
        }
    }
    
    void OnTriggerStay(Collider other)
    {
        if (!isActive) return;
        if (!IsValidTarget(other.gameObject)) return;
        
        if (damageType == TrapDamageType.Periodic)
        {
            ApplyPeriodicDamage(other.gameObject);
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        if (!isActive) return;
        if (collisionMode == TrapCollisionMode.Trigger) return;
        if (!IsValidTarget(collision.gameObject)) return;
        
        if (damageType == TrapDamageType.OnContact)
        {
            ApplyDamage(collision.gameObject);
        }
        else if (damageType == TrapDamageType.InstantKill)
        {
            ApplyInstantKill(collision.gameObject);
        }
    }
    
    void OnCollisionStay(Collision collision)
    {
        if (!isActive) return;
        if (collisionMode == TrapCollisionMode.Trigger) return;
        if (!IsValidTarget(collision.gameObject)) return;
        
        if (damageType == TrapDamageType.Periodic)
        {
            ApplyPeriodicDamage(collision.gameObject);
        }
    }
    
    bool IsValidTarget(GameObject obj)
    {
        foreach (string tag in targetTags)
        {
            if (obj.CompareTag(tag)) return true;
        }
        return false;
    }
    
    void ApplyDamage(GameObject target)
    {
        if (CanApplyDamage(target))
        {
            Player player = target.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damageAmount);
                UpdateDamageTimer(target);
                PlayDamageEffects();
            }
        }
    }
    
    void ApplyPeriodicDamage(GameObject target)
    {
        if (CanApplyDamage(target))
        {
            Player player = target.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(damageAmount);
                UpdateDamageTimer(target);
                PlayDamageEffects();
            }
        }
    }
    
    void ApplyInstantKill(GameObject target)
    {
        Player player = target.GetComponent<Player>();
        if (player != null)
        {
            player.TakeDamage(player.maxHealth);
            PlayDamageEffects();
        }
    }
    
    bool CanApplyDamage(GameObject target)
    {
        if (useGlobalCooldown)
        {
            return Time.time >= nextDamageTime;
        }
        else
        {
            if (!objectDamageTimers.ContainsKey(target))
            {
                objectDamageTimers[target] = 0f;
            }
            return Time.time >= objectDamageTimers[target];
        }
    }
    
    void UpdateDamageTimer(GameObject target)
    {
        if (useGlobalCooldown)
        {
            nextDamageTime = Time.time + damageInterval;
        }
        else
        {
            objectDamageTimers[target] = Time.time + damageCooldown;
        }
    }
    
    void PlayDamageEffects()
    {
        if (damageEffect != null)
            damageEffect.Play();
        if (damageSound != null)
            AudioSource.PlayClipAtPoint(damageSound, transform.position);
    }
    
    public void SetActive(bool active)
    {
        isActive = active;
    }
    
    public void Toggle()
    {
        isActive = !isActive;
    }
    
    public void ResetTrap()
    {
        transform.position = startPosition;
        transform.rotation = startRotation;
        movementProgress = 0f;
        movingForward = true;
        currentPathIndex = 0;
        isActive = startActive;
        objectDamageTimers.Clear();
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showGizmos) return;
        
        Gizmos.color = gizmoColor;
        
        if (movementType == TrapMovementType.Linear || movementType == TrapMovementType.PingPong)
        {
            Vector3 start = Application.isPlaying ? startPosition : transform.position;
            Vector3 end = start + moveDirection.normalized * moveDistance;
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(end, 0.3f);
        }
        else if (movementType == TrapMovementType.Circular)
        {
            Vector3 center = Application.isPlaying ? startPosition : transform.position;
            DrawCircle(center, moveDistance);
        }
        else if (movementType == TrapMovementType.Path && pathPoints != null)
        {
            for (int i = 0; i < pathPoints.Length - 1; i++)
            {
                if (pathPoints[i] != null && pathPoints[i + 1] != null)
                {
                    Gizmos.DrawLine(pathPoints[i].position, pathPoints[i + 1].position);
                    Gizmos.DrawWireSphere(pathPoints[i].position, 0.2f);
                }
            }
            if (pathPoints.Length > 0 && pathPoints[pathPoints.Length - 1] != null)
            {
                Gizmos.DrawWireSphere(pathPoints[pathPoints.Length - 1].position, 0.2f);
            }
        }
        
        if (damageType != TrapDamageType.None)
        {
            Gizmos.color = Color.red;
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                if (col is BoxCollider)
                {
                    BoxCollider box = col as BoxCollider;
                    Gizmos.DrawWireCube(transform.position + box.center, box.size);
                }
                else if (col is SphereCollider)
                {
                    SphereCollider sphere = col as SphereCollider;
                    Gizmos.DrawWireSphere(transform.position + sphere.center, sphere.radius);
                }
            }
        }
    }
    
    void DrawCircle(Vector3 center, float radius)
    {
        int segments = 32;
        float angle = 0f;
        Vector3 lastPoint = center + new Vector3(Mathf.Cos(0) * radius, 0, Mathf.Sin(0) * radius);
        
        for (int i = 1; i <= segments; i++)
        {
            angle = i * (360f / segments) * Mathf.Deg2Rad;
            Vector3 nextPoint = center + new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(lastPoint, nextPoint);
            lastPoint = nextPoint;
        }
    }
}
