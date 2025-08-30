// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// =======================
// S - Single Responsibility Principle
// =======================
// Cada clase tiene UNA única responsabilidad.

class Logger
{
    public void EscribirLog(string mensaje)
    {
        Console.WriteLine($"[LOG] {mensaje}");
    }
}

// =======================
// O - Open/Closed Principle
// =======================
// Se pueden extender nuevas formas de notificación sin modificar código existente.

interface INotificacion
{
    void Enviar(string mensaje, string destinatario);
}

class Email : INotificacion
{
    public void Enviar(string mensaje, string destinatario)
    {
        Console.WriteLine($"📧 Email enviado a {destinatario}: {mensaje}");
    }
}

class SMS : INotificacion
{
    public void Enviar(string mensaje, string destinatario)
    {
        Console.WriteLine($"📱 SMS enviado a {destinatario}: {mensaje}");
    }
}

// Si mañana queremos WhatsApp, solo extendemos:
class WhatsApp : INotificacion
{
    public void Enviar(string mensaje, string destinatario)
    {
        Console.WriteLine($"💬 WhatsApp enviado a {destinatario}: {mensaje}");
    }
}

// =======================
// L - Liskov Substitution Principle
// =======================
// Cualquier clase que implemente INotificacion puede sustituir a otra sin romper el sistema.

// =======================
// I - Interface Segregation Principle
// =======================
// Creamos interfaces más específicas, no obligamos a clases a implementar lo que no usan.

interface ITrabajador
{
    void Trabajar();
}

interface IComedor
{
    void Comer();
}

class Obrero : ITrabajador, IComedor
{
    public void Trabajar() => Console.WriteLine("👷 Obrero trabajando...");
    public void Comer() => Console.WriteLine("🍲 Obrero comiendo...");
}

class Robot : ITrabajador
{
    public void Trabajar() => Console.WriteLine("🤖 Robot trabajando...");
}

// =======================
// D - Dependency Inversion Principle
// =======================
// El Notificador depende de la abstracción INotificacion, no de una clase concreta.

class Notificador
{
    private readonly INotificacion _notificacion;
    private readonly Logger _logger;

    public Notificador(INotificacion notificacion, Logger logger)
    {
        _notificacion = notificacion;
        _logger = logger;
    }

    public void Notificar(string mensaje, string destinatario)
    {
        _notificacion.Enviar(mensaje, destinatario);
        _logger.EscribirLog($"Notificación enviada a {destinatario}");
    }
}


class Ejemplo
{
    static void Main()
    {
        Logger logger = new Logger();

        // Usando Email
        Notificador notificadorEmail = new Notificador(new Email(), logger);
        notificadorEmail.Notificar("Bienvenido al sistema", "usuario@email.com");

        // Usando SMS
        Notificador notificadorSms = new Notificador(new SMS(), logger);
        notificadorSms.Notificar("Su código es 1234", "099999999");

        // Usando WhatsApp (ejemplo de extensión con OCP)
        Notificador notificadorWhatsApp = new Notificador(new WhatsApp(), logger);
        notificadorWhatsApp.Notificar("Reunión a las 10am", "+593999888777");

        // Demostración de ISP (Robot no necesita comer)
        ITrabajador obrero = new Obrero();
        obrero.Trabajar();
        ((Obrero)obrero).Comer();

        ITrabajador robot = new Robot();
        robot.Trabajar();
    }
}
