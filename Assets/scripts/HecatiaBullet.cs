using UnityEngine;

public class HecatiaBullet : Bullet
{

    [Header("orbit")]
    public float rX = 2f;
    public float rY = 1f;
    public float ballAngleSpeed = 90f;
    public float startAngle = 0f;

    [Header("vision")]
    public bool useSortingOrder = true;
    public SpriteRenderer sprite;
    public SpriteRenderer ownerSprite;

    [SerializeField]
    bool isRevoving = false;

    [SerializeField]
    float angle = 0;

    protected override void Start()
    {
        angle = startAngle;
    }

    public override void onDespawn()
    {
        if (owner is Hecatia hecatia) hecatia.onBallDespawn(this);

        base.onDespawn();
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(tagToCmp))
        {
            if (collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                // if (collision.gameObject == gameObject) return;
                // print("aaasss");
                attackAble.attack(owner, baseDamage * owner.getDamage());
                print("collision");
                if (!isRevoving) pool?.Release(this);
            }
        }
    }

    protected override void FixedUpdateLogic()
    {
        base.FixedUpdateLogic();

        if (isRevoving)
        {
            angle += ballAngleSpeed * Time.deltaTime;
            float rad = angle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(
                Mathf.Cos(rad) * rX,
                Mathf.Sin(rad) * rY,
                0f);

            transform.position = owner.transform.position + offset;
        }

        bool behind = transform.position.y > owner.transform.position.y;
        sprite.sortingOrder = behind
            ? ownerSprite.sortingOrder - 1
            : ownerSprite.sortingOrder + 1;

    }

    public override void setOwner(LivingEntity owner)
    {
        base.setOwner(owner);
        if (owner != null && owner.gameObject.TryGetComponent<SpriteRenderer>(out var sprite))
        {
            ownerSprite = sprite;
        }
    }


    public void setOrbit(float RX, float RY)
    {
        rX = RX;
        rY = RY;
    }

    public void setRevove(bool isRevoving)
    {
        this.isRevoving = isRevoving;
        if(!isRevoving) rb.linearVelocity = Vector2.zero;
    }

    public override void onSpawn(LivingEntity owner, Vector3 position, float angle, float speed, float baseDamage, float lifeTime = -1)
    {
        base.onSpawn(owner, position, angle, speed, baseDamage, lifeTime);
        angle = startAngle;
        transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
    }

    public void setColor(Color color)
    {
        color.a = 1;
        sprite.color = color;
    }
}