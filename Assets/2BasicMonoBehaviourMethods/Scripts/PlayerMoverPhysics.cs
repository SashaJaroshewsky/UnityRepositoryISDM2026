using UnityEngine;

// Цей скрипт буде використовувати фізику для руху гравця, тому ми будемо використовувати Rigidbody для переміщення гравця
public class PlayerMoverPhysics : MonoBehaviour
{
    [SerializeField] private float _speed = 5f; // швидкість руху гравця
    [SerializeField] private float _jumpForce = 5f; // сила стрибка гравця

    private Rigidbody _rigidbody; // посилання на Rigidbody компонента гравця

    // кешований input
    private Vector2 _moveInput; // це вектор, який буде зберігати ввід користувача по горизонталі та вертикалі
    private bool _jumpPressed; // це булева змінна, яка буде зберігати інформацію про те, чи була натиснута клавіша стрибка

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    // В Update ми будемо обробляти ввід користувача і зберігати його в кешованих змінних, а в FixedUpdate ми будемо виконувати рух і стрибок на основі цих змінних.
    // Input зчитується в Update, тому що він викликається кожен кадр.
    // FixedUpdate може викликатися рідше, тому input події
    // (наприклад GetButtonDown) можуть бути пропущені.
    private void Update()
    {
        _moveInput.x = Input.GetAxis("Horizontal");
        _moveInput.y = Input.GetAxis("Vertical");

        if (Input.GetButtonDown("Jump"))
        {
            _jumpPressed = true;
        }
    }

    private void FixedUpdate()
    {
        Move();
        Jump();
    }

    // Метод Move буде відповідати за рух гравця на основі вводу користувача
    private void Move()
    {
        Vector3 movement = new Vector3(_moveInput.x, 0f, _moveInput.y);

        if (movement.sqrMagnitude > 1f)
            movement.Normalize();

        Vector3 targetPosition =
            _rigidbody.position +
            movement * _speed * Time.fixedDeltaTime; // множимо на fixedDeltaTime, щоб швидкість руху
                                                     // була незалежною від частоти physics ticks
                                                     // (переводимо швидкість у переміщення за один крок фізики)

        // MovePosition - це метод, який переміщує Rigidbody до певної позиції. Він приймає вектор, який визначає цільову позицію.
        _rigidbody.MovePosition(targetPosition);// MovePosition переміщує Rigidbody через physics solver.
                                                // Колізії та контакти враховуються,
                                                // але рух НЕ базується на силах — маса, інерція та тертя
                                                // майже не впливають на саме переміщення.
                                                // Це дає більш контрольований gameplay-рух.
                                                // MovePosition ідеально підходить для персонажів, які повинні рухатися точно і передбачувано, таких як гравці або NPC.

        // Або можна використовувати AddForce для руху гравця, але це буде залежати від конкретної механіки гри, яку ви хочете реалізувати.
        // _rigidbody.AddForce(movement * _speed, ForceMode.Force); // Враховується маса, інерція, тертя і інші фізичні властивості об'єкта, тому рух буде більш реалістичним, але менш контрольованим і передбачуваним.
        // Це може бути корисно для об'єктів, які повинні реагувати на фізику, таких як автомобілі або літаки.
        // При цьому нам не потрібно використовувати Time.fixedDeltaTime, тому що AddForce вже враховує час, який пройшов з моменту останнього виклику FixedUpdate.
        // AddForce змінює швидкість Rigidbody через фізичну симуляцію.
        // Позиція змінюється автоматично на основі нової швидкості.
        // ForceMode.Force - це режим сили, який застосовує силу постійно.
    }

    // Метод Jump буде відповідати за стрибок гравця на основі вводу користувача
    private void Jump()
    {
        if (!_jumpPressed) return;

        _jumpPressed = false;

        // AddForce - це метод, який додає силу до Rigidbody. Він приймає вектор, який визначає напрямок і величину сили, і режим сили, який визначає, як сила буде застосовуватися.
        _rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse); // Impulse — миттєва зміна швидкості (одноразовий поштовх),
                                                                         // добре підходить для стрибків.
    }

}
