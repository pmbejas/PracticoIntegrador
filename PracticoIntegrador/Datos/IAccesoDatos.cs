using System;
using System.Collections.Generic;
using System.Text;

namespace PracticoIntegrador.Datos
{
    public interface IAccesoDatos
    {
        void CrearEstructura();
        void InsertarDatosPrueba();
        void EjecutarOperaciones();
        void DemostrarRollback();
    }
}
