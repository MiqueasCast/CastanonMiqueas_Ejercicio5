Console.WriteLine("Tipo de solicitante: \n1. Empleado fijo \n2. Temporal \n3. Independiente \n4. Estudiante");
int tipoSolicitante = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Ingreso mensual:");
double ingresoMensual = double.Parse(Console.ReadLine());

Console.WriteLine("Antigüedad laboral (en meses): ");
int antiguedadLaboral = int.Parse(Console.ReadLine());

Console.Write("Monto solicitado: Q.");
double montoSolicitado = double.Parse(Console.ReadLine());

Console.WriteLine("Historial crediticio: \n1. Excelente \n2. Bueno \n3. Regular \n4. Malo");
int historialCrediticio = int.Parse(Console.ReadLine());

Console.WriteLine("Tiene fiador S/N: ");
string tieneFiador = Console.ReadLine();

if (ingresoMensual < 0 || antiguedadLaboral <0 || antiguedadLaboral > 500 || montoSolicitado < 0 || montoSolicitado > 1000000)
{
    Console.WriteLine("Datos ingresados no válidos. Por favor, revise los valores.");
}
else
{
    switch (tipoSolicitante)
    {
        case 1:
            if (historialCrediticio == 1 || historialCrediticio == 2)
            {
                if (ingresoMensual >= 5000 && antiguedadLaboral >= 12)
                {
                    Console.WriteLine("Crédito aprobado con una tasa de 6% de intereses");
                }
                else if (ingresoMensual <5000 || antiguedadLaboral<12)
                {
                    if (montoSolicitado > 100000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 10% de intereses");
                    }
                }
            }
            else if (historialCrediticio == 3)
            {
                if (ingresoMensual > 5000 || antiguedadLaboral > 12)
                {
                    Console.WriteLine("Crédito aprobado con una tasa de 15% de intereses.");
                }
                else
                {
                    if (montoSolicitado > 8000000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 16% de intereses.");
                    }
                }
            }
            else
            {
                if (tieneFiador == "s" || tieneFiador == "S")
                    if (montoSolicitado < 5000)
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de interés de 15%");
                    }
                    else
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                else
                {
                    Console.WriteLine("Credito denegado\nNo cuenta con historial crediticio");
                }
            }

            break;
        case 2:
            if (historialCrediticio == 1 || historialCrediticio == 2)
            {
                if (ingresoMensual >= 5000 && antiguedadLaboral >= 12)
                {
                    Console.WriteLine("Crédito aprobado con una tasa de 6% de intereses");
                }
                else if (ingresoMensual < 5000 || antiguedadLaboral < 12)
                {
                    if (montoSolicitado > 80000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 12% de intereses");
                    }
                }
            }
            else if (historialCrediticio == 3)
            {
                if (ingresoMensual > 5000 || antiguedadLaboral > 12)
                {
                    if (montoSolicitado > 50000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 18% de intereses.");
                    }
                }
                else
                {
                    Console.WriteLine("Credito denegado\nMotivo: requisitos no cumplidos");
                }
            }
            else
            {
                if (tieneFiador == "s" || tieneFiador == "S")
                    if (montoSolicitado < 5000)
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de interés de 15%");
                    }
                    else
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                else
                {
                    Console.WriteLine("Credito denegado\nNo cuenta con historial crediticio");
                }
            }

            break;
        case 3:
            if (historialCrediticio == 1 || historialCrediticio == 2)
            {
                if (ingresoMensual >= 5000 && antiguedadLaboral >= 12)
                {
                    Console.WriteLine("Crédito aprobado con una tasa de 6% de intereses");
                }
                else if (ingresoMensual < 5000 || antiguedadLaboral < 12)
                {
                    if (montoSolicitado > 50000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 15% de intereses");
                    }
                }
            }
            else if (historialCrediticio == 3)
            {
                if (ingresoMensual > 5000 || antiguedadLaboral > 12)
                {
                    if (montoSolicitado > 30000)
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                    else
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de 20% de intereses.");
                    }
                }
                else
                {
                    Console.WriteLine("Credito denegado\nMotivo: requisitos no cumplidos");
                }
            }
            else
            {
                if (tieneFiador == "s" || tieneFiador == "S")
                    if (montoSolicitado < 5000)
                    {
                        Console.WriteLine("Crédito aprobado con una tasa de interés de 15%");
                    }
                    else
                    {
                        Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                    }
                else
                {
                    Console.WriteLine("Credito denegado\nNo cuenta con historial crediticio");
                }
            }
            break;
        case 4:
            if (tieneFiador == "s" || tieneFiador == "S")
                if (montoSolicitado < 5000)
                {
                    Console.WriteLine("Crédito aprobado con una tasa de interés de 10%");
                }
                else
                {
                    Console.WriteLine("Credito denegado\nMonto solicitado no autorizado");
                }
            else
            {
                Console.WriteLine("Credito denegado\nNo cuenta con historial crediticio");
            }
            break;
        default:
                        Console.WriteLine("Tipo de solicitante no válido. Por favor, ingrese un número entre 1 y 4.");
            break;
    }

}