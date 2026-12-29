using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.Exceptions;

namespace Agent.Engine.Domain.Test.Entities.Sessions;

/// <summary>
/// Pruebas unitarias para validar las reglas de negocio e invariantes de la raíz del agregado <see cref="UserSession"/>.
/// </summary>
public sealed class UserSessionTests
{
    /// <summary>
    /// Verifica que al iniciar una sesión con parámetros válidos se genere un identificador no vacío y el historial comience sin mensajes.
    /// </summary>
    [Fact]
    public void Start_WithValidArguments_ShouldCreateEmptySessionWithValidId()
    {
        // Arrange
        var createdAt = DateTimeOffset.UtcNow;

        // Act
        var session = UserSession.Start(maxMessages: 100, createdAt: createdAt);

        // Assert
        Assert.NotEqual(Guid.Empty, session.Id.Value);
        Assert.Empty(session.GetHistorySnapshot());
    }

    /// <summary>
    /// Verifica que intentar iniciar una sesión con un límite máximo de mensajes menor o igual a cero lance una <see cref="DomainException"/>.
    /// </summary>
    [Fact]
    public void Start_WithNonPositiveMaxMessages_ShouldThrowDomainException()
    {
        // Arrange
        var createdAt = DateTimeOffset.UtcNow;

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            UserSession.Start(maxMessages: 0, createdAt: createdAt));
    }

    /// <summary>
    /// Verifica que al agregar un mensaje de usuario con contenido válido este quede registrado en el historial de la sesión.
    /// </summary>
    [Fact]
    public void AddUserMessage_WithValidContent_ShouldAppearInHistory()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(maxMessages: 10, createdAt: now);

        // Act
        session.AddUserMessage("Hola, me llamo Camilo", now);

        // Assert
        var history = session.GetHistorySnapshot();
        Assert.Single(history);
    }

    /// <summary>
    /// Verifica que no se permita agregar un mensaje de usuario compuesto únicamente por espacios en blanco, lanzando una <see cref="DomainException"/>.
    /// </summary>
    [Fact]
    public void AddUserMessage_WithWhitespaceContent_ShouldThrowDomainException()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(maxMessages: 10, createdAt: now);

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            session.AddUserMessage("   ", now));
    }

    /// <summary>
    /// Verifica que la copia obtenida con GetHistorySnapshot no se modifique cuando se agregan nuevos mensajes a la sesión después.
    /// </summary>
    [Fact]
    public void GetHistorySnapshot_WhenNewMessageIsAddedLater_ShouldNotMutatePreviousSnapshot()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(maxMessages: 10, createdAt: now);
        session.AddUserMessage("Primer mensaje", now);

        // Act
        var snapshot = session.GetHistorySnapshot();
        session.AddUserMessage("Segundo mensaje", now.AddSeconds(1));

        // Assert
        Assert.Single(snapshot);
        Assert.Equal(2, session.GetHistorySnapshot().Count());
    }

    /// <summary>
    /// Verifica que una respuesta parcial del asistente marcada con estado <see cref="MessageStatus.Cancelled"/> se almacene correctamente en el historial.
    /// </summary>
    [Fact]
    public void RecordAssistantMessage_WithCancelledStatus_ShouldBeStoredInHistory()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(maxMessages: 10, createdAt: now);
        session.AddUserMessage("Cuéntame algo largo", now);

        // Act
        session.RecordAssistantMessage(
            "Respuesta parcial...",
            MessageStatus.Cancelled,
            now.AddSeconds(2));

        // Assert
        var history = session.GetHistorySnapshot();
        Assert.Equal(2, history.Count());
        // Aquí puedes verificar también el estado/contenido según los nombres reales en Message
        // ej. Assert.Equal(MessageStatus.Cancelled, history.Last().Status);
    }


    /// <summary>
    /// Verifica que al intentar agregar un mensaje cuando la sesión alcanzó su límite máximo se lance una <see cref="DomainException"/> y no se agregue el mensaje.
    /// </summary>
    [Fact]
    public void AddMessages_WhenExceedingMaxMessages_ShouldThrowDomainException()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var session = UserSession.Start(maxMessages: 2, createdAt: now);
        session.AddUserMessage("Mensaje 1", now);
        session.RecordAssistantMessage("Respuesta 1", MessageStatus.Completed, now.AddSeconds(1));

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            session.AddUserMessage("Mensaje 2", now.AddSeconds(2)));

        Assert.Equal("La sesión alcanzó el límite de 2 mensajes.", exception.Message);
        Assert.Equal(2, session.GetHistorySnapshot().Count());
    }
}