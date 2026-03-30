using UnityEngine; // Підключення простору імен UnityEngine для доступу до класів та методів Unity

// Визначення класу MonoBehaviourScript, який наслідує від MonoBehaviour
// Цей клас буде використовуватися для демонстрації базових методів MonoBehaviour
// MonoBehaviour - це базовий клас для всіх скриптів в Unity, який надає доступ до основних методів життєвого циклу об'єктів
// Він дозволяє створювати компоненти, які можна додавати до об'єктів у сцені та взаємодіяти з ними

// public - це модифікатор доступу, який дозволяє іншим класам та об'єктам отримувати доступ до цього класу
// class - це ключове слово для визначення класу в C#. Клас є шаблоном для створення об'єктів і може містити поля, властивості, методи та інші члени
// MonoBehaviourScript - це ім'я класу, яке ми вибрали для цього скрипта. Ви можете назвати його будь-яким іншим ім'ям,
// але зазвичай рекомендується використовувати описові імена, які відображають призначення класу
// : - це оператор наслідування, який вказує, що MonoBehaviourScript наслідує від MonoBehaviour.
// Це означає, що MonoBehaviourScript має всі властивості та методи MonoBehaviour, а також може додавати свої власні
public class MonoBehaviourScript : MonoBehaviour
// {} - це фігурні дужки, які визначають тіло класу. Всі поля, властивості та методи класу повинні бути розміщені всередині цих дужок
{
    // MonoBehaviour надає кілька базових методів, які викликаються в різні моменти життєвого циклу об'єкта. Ось деякі з них:

    // Awake() - викликається один раз при створенні об'єкта, незалежно від того, чи є він активним чи ні.
    // Використовується для ініціалізації змінних та налаштування об'єкта
    private void Awake()
    {
        // Debug - це клас, який надає методи для виведення повідомлень в консоль Unity. Це корисно для відлагодження та перевірки роботи коду
        // Debug.Log() - це метод, який дозволяє виводити повідомлення в консоль Unity. Це корисно для відлагодження та перевірки роботи коду
        Debug.Log("Awake method called");
    }
    // Start() - викликається один раз при першому запуску об'єкта. Використовується для ініціалізації змінних та налаштування об'єкта
    private void Start()
    {
        Debug.Log("Start method called");
    }
    // Update() - викликається кожного кадру. Використовується для оновлення логіки гри, обробки вводу та інших дій, які повинні виконуватися постійно
    private void Update()
    {
        Debug.Log("Update method called");
    }
    // FixedUpdate() - викликається з фіксованим інтервалом часу, незалежно від частоти кадрів. Використовується для фізичних обчислень та руху об'єктів
    // Часовий інтервал для виклику FixedUpdate() можна налаштувати в Unity через Edit > Project Settings > Time > Fixed Timestep.
    // За замовчуванням він встановлений на 0.02 секунди, що означає, що FixedUpdate() буде викликатися 50 разів на секунду.
    private void FixedUpdate()
    {
        Debug.Log("FixedUpdate method called");
    }
    // LateUpdate() - викликається після всіх Update() методів. Використовується для оновлення логіки, яка повинна виконуватися після оновлення всіх інших об'єктів
    private void LateUpdate()
    {
        Debug.Log("LateUpdate method called");
    }
    // OnEnable() - викликається, коли об'єкт стає активним. Використовується для налаштування об'єкта або підписки на події
    private void OnEnable()
    {
        Debug.Log("OnEnable method called");
    }
    // OnDisable() - викликається, коли об'єкт стає неактивним. Використовується для очищення ресурсів або відписки від подій
    private void OnDisable()
    {
        Debug.Log("OnDisable method called");
    }
    // OnDestroy() - викликається, коли об'єкт знищується. Використовується для очищення ресурсів або виконання інших дій перед знищенням об'єкта
    private void OnDestroy()
    {
        Debug.Log("OnDestroy method called");
    }
    // OnCollisionEnter() - викликається, коли об'єкт стикається з іншим об'єктом. Використовується для обробки колізій та взаємодії між об'єктами
    // Для того щоб метод OnCollisionEnter() працював належним чином, об'єкти повинні мати компоненти Collider та Rigidbody.
    // Collider дозволяє об'єктам взаємодіяти з фізичними об'єктами в сцені, а Rigidbody надає фізичні властивості, такі як маса та гравітація.
    // Якщо один з об'єктів не має цих компонентів, колізія не буде оброблятися, і метод OnCollisionEnter() не буде викликатися.
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter method called with " + collision.gameObject.name);
    }
    // OnCollisionExit() - викликається, коли об'єкт перестає стикатися з іншим об'єктом. Використовується для обробки завершення колізій та взаємодії між об'єктами
    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("OnCollisionExit method called with " + collision.gameObject.name);
    }
    // OnCollisionStay() - викликається, коли об'єкт знаходиться в колізії з іншим об'єктом. Використовується для обробки колізій та взаємодії між об'єктами
    private void OnCollisionStay(Collision collision)
    {
        Debug.Log("OnCollisionStay method called with " + collision.gameObject.name);
    }
    // OnTriggerEnter() - викликається, коли об'єкт входить у тригер. Використовується для обробки взаємодії з тригерами, які не мають фізичних властивостей
    // Для того щоб метод OnTriggerEnter() працював належним чином, об'єкти повинні мати компоненти Collider, причому один з них повинен бути налаштований як тригер (Is Trigger).
    // Якщо об'єкт не має цих компонентів або якщо жоден з них не налаштований як тригер, метод OnTriggerEnter() не буде викликатися при взаємодії між об'єктами.
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnTriggerEnter method called with " + other.gameObject.name);
    }
    // OnTriggerExit() - викликається, коли об'єкт виходить з тригера. Використовується для обробки завершення взаємодії з тригерами
    // Такі ж вимоги, як і для OnTriggerEnter()
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("OnTriggerExit method called with " + other.gameObject.name);
    }

    // OnTriggerStay() - викликається, коли об'єкт знаходиться в тригере. Використовується для обробки взаємодії з тригерами, які не мають фізичних властивостей
    // Такі ж вимоги, як і для OnTriggerEnter()
    private void OnTriggerStay(Collider other)
    {
        Debug.Log("OnTriggerStay method called with " + other.gameObject.name);
    }

    // Reset() - викликається, коли об'єкт скидається в редакторі. Використовується для ініціалізації змінних або налаштування об'єкта при створенні нового екземпляра
    // Цей метод викликається, коли ви вибираєте об'єкт у редакторі та натискаєте кнопку "Reset" в інспекторі. Він також викликається при створенні нового екземпляра об'єкта.
    private void Reset()
    {
        Debug.Log("Reset method called");
    }

    // Це основні методи MonoBehaviour, які часто використовуються для створення логіки гри та взаємодії між об'єктами.
    // Однак існує багато інших методів, які можна використовувати в залежності від потреб вашої гри.
    // Ви можете знайти повний список методів MonoBehaviour в офіційній документації Unity.
    // https://docs.unity3d.com/ScriptReference/MonoBehaviour.html
    #region
    //=================================================================================================================================================//
    // Які є ще базові методи MonoBehaviour? Ось деякі з них:
    // OnMouseDown() - викликається, коли користувач натискає на об'єкт за допомогою миші. Використовується для обробки вводу від миші
    private void OnMouseDown()
    {
        Debug.Log("OnMouseDown method called");
    }
    // OnMouseUp() - викликається, коли користувач відпускає кнопку миші після натискання на об'єкт. Використовується для обробки завершення вводу від миші
    private void OnMouseUp()
    {
        Debug.Log("OnMouseUp method called");
    }
    // OnMouseEnter() - викликається, коли курсор миші входить в область об'єкта. Використовується для обробки взаємодії з курсором миші
    private void OnMouseEnter()
    {
        Debug.Log("OnMouseEnter method called");
    }
    // OnMouseExit() - викликається, коли курсор миші покидає область об'єкта. Використовується для обробки завершення взаємодії с курсором миші
    private void OnMouseExit()
    {
        Debug.Log("OnMouseExit method called");
    }
    // OnMouseOver() - викликається, коли курсор миші знаходиться над об'єктом. Використовується для обробки взаємодії с курсором миші
    private void OnMouseOver()
    {
        Debug.Log("OnMouseOver method called");
    }
    // OnBecameVisible() - викликається, коли об'єкт стає видимим для камери. Використовується для обробки логіки, яка повинна виконуватися, коли об'єкт видимий
    private void OnBecameVisible()
    {
        Debug.Log("OnBecameVisible method called");
    }
    // OnBecameInvisible() - викликається, когда объект становится невидимым для камеры. Используется для обработки логики, которая должна выполняться, когда объект невидим
    private void OnBecameInvisible()
    {
        Debug.Log("OnBecameInvisible method called");
    }
    // OnApplicationQuit() - викликається, коли додаток закривається. Використовується для виконання логіки перед закриттям додатка 
    private void OnApplicationQuit()
    {
        Debug.Log("OnApplicationQuit method called");
    }
    // OnApplicationPause() - викликається, коли додаток призупиняється або відновлюється. Використовується для обробки логіки при призупиненні або відновленні додатка
    private void OnApplicationPause(bool pauseStatus)
    {
        Debug.Log("OnApplicationPause method called with pauseStatus: " + pauseStatus);
    }
    // OnApplicationFocus() - викликається, коли додаток отримує або втрачає фокус. Використовується для обробки логіки при отриманні або потері фокуса додатка
    private void OnApplicationFocus(bool hasFocus)
    {
        Debug.Log("OnApplicationFocus method called with hasFocus: " + hasFocus);
    }
    // OnTransformChildrenChanged() - викликається, коли змінюється кількість або порядок дочірніх об'єктів. Використовується для обробки логіки при зміні структури ієрархії об'єктів
    private void OnTransformChildrenChanged()
    {
        Debug.Log("OnTransformChildrenChanged method called");
    }
    // OnTransformParentChanged() - викликається, коли змінюється батьківський об'єкт. Використовується для обробки логіки при зміні батьківської ієрархії об'єктів
    private void OnTransformParentChanged()
    {
        Debug.Log("OnTransformParentChanged method called");
    }
    // OnDidApplyAnimationProperties() - викликається, коли анімаційні властивості були застосовані. Використовується для обробки логіки після застосування анімаційних властивостей
    private void OnDidApplyAnimationProperties()
    {
        Debug.Log("OnDidApplyAnimationProperties method called");
    }
    // OnCanvasGroupChanged() - викликається, коли змінюється група канваса. Використовується для обробки логіки при зміні групи канваса
    private void OnCanvasGroupChanged()
    {
        Debug.Log("OnCanvasGroupChanged method called");
    }
    // OnRectTransformDimensionsChange() - викликається, коли змінюються розміри RectTransform. Використовується для обробки логіки при зміні розмірів UI елементів
    private void OnRectTransformDimensionsChange()
    {
        Debug.Log("OnRectTransformDimensionsChange method called");
    }
    #endregion

}
