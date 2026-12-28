namespace LoyaltyStore.Business.Authentication;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("El correo o la contraseña son incorrectos")
    {
    }
}
