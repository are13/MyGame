using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Player : LivingEntity, IAttackAble, IFeetEntity
{

    public float chargeSpeed;
    // public UnityEvent<List<ItemStack>, List<int>> onPlayerInventoryChange;
    public UnityEvent<Player, Vector2> onPlayerSelectingOptions;
    public float chargeCD;
    public float attackRange = 1.5f;
    public Inventory inventoryUI;
    public ItemStorer storer;
    public int inventorySize;
    public TitleInfo titleInfo;
    public TitleInfo globalInfo;
    public Prompt globalPrompt;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI chargeText;
    public TextMeshProUGUI attackText;
    // public Prompt prompt;
    // public InfoText infoText;
    public Option dieOption;
    public bool hasDie = false;
    public Grid grid;
    public Tilemap ground;
    public Tilemap obstacles;
    public float maxPower = 200;
    public PowerSystem power = new PowerSystem();
    public PlayerObj playerObj;
    [field: SerializeField]
    public GameObject feetObj { set; get; }
    // List<ItemStack> inventory;
    List<IInteractable> nearBy;
    int idxSelected = 0;
    float chargeTimer;
    bool isChargingLogical = false;
    bool isOpeningInventory = false;
    bool isLookingInfo = false;
    bool isInteracting = false;
    state interactingType = state.NONE;
    bool isImmune = false;
    Vector2 move;
    Animator playerAnime;
    static readonly int isWalking = Animator.StringToHash("isWalking");
    static readonly int isAttacking = Animator.StringToHash("isAttacking");
    static readonly int isCharging = Animator.StringToHash("isCharging");
    static readonly int isHurting = Animator.StringToHash("isHurting");
    // Vector2 selecting = new Vector2();

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(transform.parent.gameObject);
        // gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {

        base.Start();
        playerAnime = GetComponent<Animator>();
        nearBy = new List<IInteractable>();
        storer = new ItemStorer(inventorySize);
        power.init(maxPower);

        //UI
        healthBar.GetComponent<HealthBarUIController>().init(maxHealth, currentHealth);
        inventoryUI.init(inventorySize);
        inventoryUI.bind(storer);
        attackText.text = "Attack : " + damage;
        speedText.text = "Speed : " + speed;
        chargeText.text = "Charge Speed : " + chargeSpeed;

    }

    protected override void updateForced()
    {
        base.updateForced();
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {

            if (isInteracting)
            {
                switch (interactingType)
                {
                    case state.DIALOG:
                        {

                            GameManager.manager.dialogManager.updateNext();
                            break;
                        }
                    case state.CONTAINER:
                        {
                            GameManager.manager.containerManager.close();
                            interactingType = state.NONE;
                            break;
                        }
                }
            }
            else
            {

                if (GameManager.manager.isFrozen) return;
                if (nearBy.Count > 0)
                {
                    if (Keyboard.current.bKey.wasPressedThisFrame)
                    {
                        GameManager.manager.promptManager.execute();
                    }
                }
            }
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {

            if (interactingType == state.SETTINGS)
            {

                GameManager.manager.shouldResume();
                interactingType = state.NONE;
            }
            else if (interactingType == state.NONE)
            {
                GameManager.manager.shouldFrozen(true);
                interactingType = state.SETTINGS;
            }
            else if (interactingType == state.CONTAINER)
            {
                GameManager.manager.containerManager.close();
                interactingType = state.NONE;
            }
        }

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            GameManager.manager.showPlayerInfo(!GameManager.manager.isFrozen);
        }
    }

    // Update is called once per frame
    protected override void updateLogic()
    {
        if (Keyboard.current.eKey.wasReleasedThisFrame)
        {
            isOpeningInventory = !isOpeningInventory;
        }

        idxSelected = Mathf.Clamp(idxSelected + (Keyboard.current.rightArrowKey.wasPressedThisFrame ? 1 : 0) - (Keyboard.current.leftArrowKey.wasPressedThisFrame ? 1 : 0), 0, isOpeningInventory ? inventorySize - 1 : inventoryUI.hotBarSize - 1);
        if (isOpeningInventory)
        {

            inventoryUI.gameObject.SetActive(true);
            int temp = ((Keyboard.current.upArrowKey.wasPressedThisFrame ? 1 : 0) - (Keyboard.current.downArrowKey.wasPressedThisFrame ? 1 : 0)) * inventoryUI.hotBarSize;
            if (temp != 0)
            {
                temp += idxSelected;
                idxSelected = (temp >= inventorySize || temp < 0) ? idxSelected : temp;
                inventoryUI.updateSelected(idxSelected);
            }
        }
        else inventoryUI.gameObject.SetActive(false);

        if (GameManager.manager.isFrozen)
        {
            return;
        }

        if (interactingType != state.CONTAINER)
        {
            for (int i = 0; i < inventoryUI.hotBarSize; i++)
            {
                if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
                {
                    inventoryUI.updateSelected(i);
                    idxSelected = i;
                    break;
                }
            }
        }

        if (move.magnitude > 1e-3)
        {
            playerAnime.SetBool(isWalking, true);

            if (Keyboard.current.aKey.isPressed) transform.eulerAngles = new Vector3(0, 180, 0);
            else if (Keyboard.current.dKey.isPressed) transform.eulerAngles = new Vector3(0, 0, 0);
            // else if (Keyboard.current.upArrowKey.isPressed) transform.eulerAngles = new Vector3(0, 90, 0);
            // else if (Keyboard.current.downArrowKey.isPressed) transform.eulerAngles = new Vector3(0, -90, 0);
        }
        else playerAnime.SetBool(isWalking, false);

        if (!isInteracting && Mouse.current.rightButton.wasPressedThisFrame)
        {

            playerAnime.SetBool(isCharging, true);
            var temp = storer.getItem(idxSelected);

            if (temp != null && temp.item is IUsable usable && temp.item is not ILeftClickUsable)
            {

                // print("usable");

                // temp.amount--;
                // if (temp.amount < 0) storer.setItem(idxSelected, null);
                usable.use(this, temp);
                // onPlayerInventoryChange?.Invoke(inventory, new List<int> { idxSelected });
            }
            else if (chargeTimer <= 0)
            {
                charge();
                chargeTimer = chargeCD;
                playerAnime.SetBool(isCharging, true);
            }


        }

        // if (inventory[idxSelected] != null && inventory[idxSelected].amount <= 0) inventory[idxSelected] = null;



        if (Keyboard.current.rKey.wasPressedThisFrame) isLookingInfo = !isLookingInfo;
    }

    protected override void updateFixedLogic()
    {

        base.updateFixedLogic();
        power.update(Time.fixedDeltaTime);
        // print(player.linearVelocity);

        if (isInteracting)
        {
            move = Vector2.zero;
            selfRb.linearVelocity = Vector2.zero;
            playerAnime.SetBool(isWalking, false);
            playerAnime.SetBool(isCharging, false);
            playerAnime.SetBool(isAttacking, false);
            isChargingLogical = false;
            chargeTimer = 0f;
            return;
        }

        moves();

        if (chargeTimer <= 0)
        {

            // isChargingLogical = false;
            if (Mouse.current.rightButton.isPressed)
            {

                var temp = storer.getItem(idxSelected);
                if (temp != null && temp.item is IUsable usable && temp.item is not ILeftClickUsable)
                {

                    // print("usable");

                    // temp.amount--;
                    // if (temp.amount < 0) storer.setItem(idxSelected, null);
                    // onPlayerInventoryChange?.Invoke(inventory, new List<int> { idxSelected });
                }
                else
                {
                    // charge();
                    // chargeTimer = chargeCD;
                }

            }
        }
        else chargeTimer -= Time.deltaTime;

        if (attackTimer <= 0 && Mouse.current.leftButton.isPressed)
        {

            attackTimer = attackCD;

            var selected = storer.getItem(idxSelected);
            if (selected != null && selected.item is ILeftClickUsable leftClickUsable)
            {

                playerAnime.SetBool(isAttacking, true);
                leftClickUsable.use(this, selected);
            }
            else attack();
        }

        if (grid != null && ground != null && obstacles != null)
        {

            print($"isGround : {ground.HasTile(grid.WorldToCell(transform.position))}");
            print($"isObstacles : {obstacles.HasTile(grid.WorldToCell(transform.position))}");
        }
    }

    void attack()
    {

        playerAnime.SetBool(isAttacking, true);
        Collider2D[] result = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D target in result)
        {

            if (target.gameObject.TryGetComponent<IAttackAble>(out var attackAble))
            {
                if (attackAble != null)
                {

                    attackAble.attack(this, damage);
                }
            }
        }
    }

    void moves()
    {

        if (isChargingLogical || isInteracting) return;

        move.x = ((Keyboard.current.dKey.isPressed) ? 1 : 0) - ((Keyboard.current.aKey.isPressed) ? 1 : 0);
        move.y = ((Keyboard.current.wKey.isPressed) ? 1 : 0) - ((Keyboard.current.sKey.isPressed) ? 1 : 0);

        if (move.magnitude > 1e-2)
        {

            move.Normalize();
            move *= speed;

            selfRb.linearVelocity = move;
        }
        else selfRb.linearVelocity = Vector2.zero;

    }

    void charge()
    {

        selfRb.linearVelocity = move.normalized * chargeSpeed;
        isChargingLogical = true;
    }

    public void endAttack()
    {

        playerAnime.SetBool(isAttacking, false);
    }

    public void endCharge()
    {

        playerAnime.SetBool(isCharging, false);
        isChargingLogical = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("item"))
        {
            ItemData temp = collision.gameObject.GetComponent<ItemData>();
            if (temp?.s != null)
            {
                if (pickItem(temp.s)) GameManager.manager.itemEntityManager.removeItemEntity(collision.gameObject);
            }
        }

        if (collision.gameObject.TryGetComponent<IInteractable>(out var interactable))
        {
            // print($"{collision.tag} entered.");
            nearBy.Add(interactable);
            GameManager.manager.promptManager.updateNearBy(nearBy);


        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {

        if (collision.gameObject.TryGetComponent<IInteractable>(out var interactable))
        {

            nearBy.Remove(interactable);
            GameManager.manager.promptManager.updateNearBy(nearBy);
        }
    }

    public override void hurt(float _damage)
    {

        // print(_damage);
        if (isImmune) return;
        float before = currentHealth;
        base.hurt(_damage);

        if (currentHealth < before) playerAnime.SetBool(isHurting, true);

        if (currentHealth <= 0)
        {

            // Destroy(gameObject);
            gameObject.SetActive(false);
            hasDie = true;
            GameManager.manager.onPlayerDie();
        }
    }

    public void endHurting()
    {
        playerAnime.SetBool(isHurting, false);
    }

    public override void setSpeed(float speed)
    {
        base.setSpeed(speed);
        speedText.text = "Speed : " + speed;
    }

    public override void setAttack(float attack)
    {
        base.setAttack(attack);
        attackText.text = "Attack : " + damage;
    }

    public void setChargeSpeed(float chargeSpeed)
    {

        this.chargeSpeed = chargeSpeed;
        chargeText.text = "Speed : " + chargeSpeed;
    }

    public void addItem(ItemStack itemStack)
    {

        pickItem(itemStack);
    }

    public bool pickItem(ItemStack itemStack)
    {
        return storer.addItem(itemStack);
    }

    public void restart()
    {
        hasDie = false;
        currentHealth = maxHealth;
        setHealth(maxHealth);
        power.refill();
        // transform.position = Vector2.zero;
        transform.localScale = initScale;
        spriteRenderer.color = initColor;
        healthBar.SetActive(true);

        storer.removeAll();
    }

    public ItemStack removeItemWithoutDestory(int idx)
    {

        // inventory.RemoveAt(idx);
        // onPlayerInventoryChange?.Invoke(inventory, new List<int> { idx });
        var temp = storer.getItem(idx);
        storer.setItem(idx, null);
        return temp;
    }

    public void dieInfo()
    {

        print(globalInfo);
        globalInfo.setShow("You Died.", -1);
        // globalPrompt.addOptions(new List<Option>{new Option().init()});

        // globalPrompt.addOptions(new List<Option>{dieOption.init((p) =>
        // {

        //     p.restart();
        //     p.globalPrompt.removeAll();
        //     p.globalInfo.endShow();
        // },"Restart")});

    }

    public void inDialog()
    {
        isInteracting = true;
        interactingType = state.DIALOG;
    }
    public void outDialog()
    {
        isInteracting = false;
        interactingType = state.DIALOG;
    }

    public void setInteracting(state s)
    {
        isInteracting = s != state.NONE;
        interactingType = s;
    }

    public void setSelected(int idx)
    {
        idxSelected = idx;
        GameManager.manager.dragManager.startDragging(storer, idx, storer.getItem(idx));
    }

    public void attack(LivingEntity attacker, float damage)
    {
        // print($"attacker:{attacker},damage:{damage}");
        if (attacker == this) return;
        hurt(damage);
    }

    public ItemStorer getIventory() => storer;
    public float getCurrentPower => power.current;
    public Vector2 getAimDirection()
    {

        var cam = playerObj.playerCam;
        if (cam == null || Mouse.current == null) return transform.right;

        var mouseWorld = (Vector2)cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var dir = mouseWorld - (Vector2)transform.position;

        return dir.sqrMagnitude < 1e-4f ? (Vector2)transform.right : dir.normalized;
    }

    public void eatFood(float hpRecover, float powerRecover)
    {

        if (!isDie && power != null)
        {
            setHealth(currentHealth + hpRecover);
            power.restore(powerRecover);
        }
    }
}

public enum state
{

    DIALOG, CONTAINER, SETTINGS, NONE
}