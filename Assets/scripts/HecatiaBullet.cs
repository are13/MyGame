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


    bool isRevoving = false;

    [SerializeField]
    float angle = 0;

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(tagToCmp))
        {
            if (collision.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                // if (collision.gameObject == gameObject) return;
                // print("aaasss");
                attackAble.attack(owner, baseDamage * owner.getDamage());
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
        if(owner != null && owner.TryGetComponent<SpriteRenderer>(out var sprite))
        {
            ownerSprite = sprite;
        }
    }

    public void setRevove(bool isRevoving)
    {
        this.isRevoving = isRevoving;
    }

    public void setColor(Color color)
    {
        sprite.color = color;
    }
}