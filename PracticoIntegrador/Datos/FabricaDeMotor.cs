using System;
using System.Collections.Generic;
using System.Text;

namespace PracticoIntegrador.Datos
{
    public static class FabricaDeMotor
    {
        public static IAccesoDatos Crear(Motor m)
        {
            switch (m)
            {
                case Motor.PostgreSql:
                    return new AccesoPostgres();
                case Motor.SqlServer:
                     return new AccesoSqlServer();
                case Motor.MySql:
                     return new AccesoMySql();

                default:
                    throw new ArgumentException("Motor no soportado");
            }
        }
    }
}
