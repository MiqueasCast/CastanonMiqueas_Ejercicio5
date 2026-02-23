Console.WriteLine("Tipo de solicitante: \n1. Empleado fijo \n2. Temporal \n3. Independiente \n4. Estudiante");
int tipoSolicitante = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingreso mensual:");
double ingresoMensual = double.Parse(Console.ReadLine());

Console.WriteLine("Antigüedad laboral (en meses): ");
int antiguedadLaboral = int.Parse(Console.ReadLine());

Console.WriteLine("Monto solicitado: Q.");
double montoSolicitado = double.Parse(Console.ReadLine());

Console.WriteLine("Historial crediticio: \n1. Excelente \n2. Bueno \n3. Regular \n4. Malo");
int historialCrediticio = int.Parse(Console.ReadLine());

Console.WriteLine("Tiene fiador S/N: ");
string tieneFiadorInput = Console.ReadLine();

