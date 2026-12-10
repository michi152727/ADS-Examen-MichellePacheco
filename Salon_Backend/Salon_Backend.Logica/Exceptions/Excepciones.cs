namespace Salon_Backend.Logica.Exceptions;

public class NotFoundException(string message) : Exception(message);
public class BadRequestException(string message) : Exception(message);
public class ConflictException(string message) : Exception(message);
