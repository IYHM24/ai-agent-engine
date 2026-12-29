using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Enums;
using Agent.Engine.Domain.ValueObjects.Ids;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;

namespace Agent.Engine.Domain.Test;

public class UnitTestAgentEngine
{
    [Fact]
    public void Se_debe_crear_una_nueva_sesion_de_usuario()
    {
        UserSession sesion_de_usuario = UserSession.Start(1, DateTimeOffset.UtcNow);
        Assert.NotNull(sesion_de_usuario);
    }

    //[Fact]
    //public void Message_Debe_Ser_Igual()
    //{
    //    MessageId id = MessageId.New();
    //    MessageRole role = MessageRole.User;

    //    var pet1 = new Message
    //    {
    //        Id = id,
    //        Role = role,
    //        Content = content,
    //        Status = status,
    //        CreatedAt = createdAt
    //    };

    //    var pet2 = new Message
    //    {
    //        Id = id,
    //        Name = "Fido",
    //        Age = 3
    //    };

    //    Assert.True(pet1 == pet2);
    //}

    //[Fact]
    //public void Validacion_Por_Hashcode_De_Message()
    //{
    //    MessageId id = MessageId.New();
    //    var pet1 = new Message
    //    {
    //        Id = id,
    //        Name = "Fido",
    //        Age = 3
    //    };
    //    var pet2 = new Message
    //    {
    //        Id = id,
    //        Name = "Fido",
    //        Age = 3
    //    };
    //    Assert.Equal(pet1.GetHashCode(), pet2.GetHashCode());
    //}
}
