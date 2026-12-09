using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Datos
{
    public class DatosGestion
    {
        public int GuardarCliente(Cliente cliente)
        {
            try
            {
                using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
                conexion.Open();

                using SqlCommand existe = new SqlCommand(
                    "SELECT COUNT(*) FROM Clientes WHERE Documento = @Documento", conexion);

                existe.Parameters.AddWithValue("@Documento", cliente.Documento);

                if (Convert.ToInt32(existe.ExecuteScalar()) > 0)
                {
                    return -1;
                }

                const string consulta = @"INSERT INTO Clientes
            (Tipo, Documento, Nombre, Telefono, Email, Direccion)
            VALUES (@Tipo, @Documento, @Nombre, @Telefono, @Email, @Direccion)";

                using SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@Tipo", cliente.Tipo);
                comando.Parameters.AddWithValue("@Documento", cliente.Documento);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Email", cliente.Email);
                comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                return comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al guardar el cliente en la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error al guardar el cliente: " + ex.Message, ex);
            }
        }

        public int ModificarCliente(Cliente cliente)
        {
            const string consulta = @"UPDATE Clientes SET Tipo=@Tipo, Documento=@Documento,
        Nombre=@Nombre, Telefono=@Telefono, Email=@Email, Direccion=@Direccion
        WHERE IdCliente=@IdCliente";

            try
            {
                using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
                using SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@IdCliente", cliente.Id);
                comando.Parameters.AddWithValue("@Tipo", cliente.Tipo);
                comando.Parameters.AddWithValue("@Documento", cliente.Documento);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Email", cliente.Email);
                comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                conexion.Open();

                return comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al modificar el cliente en la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error al modificar el cliente: " + ex.Message, ex);
            }
        }

        public int EliminarCliente(int idCliente)
        {
            try
            {
                using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

                using SqlCommand comando = new SqlCommand(
                    "DELETE FROM Clientes WHERE IdCliente=@IdCliente", conexion);

                comando.Parameters.AddWithValue("@IdCliente", idCliente);

                conexion.Open();

                return comando.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al eliminar el cliente en la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error al eliminar el cliente: " + ex.Message, ex);
            }
        }

        public DataTable ListarClientes()
        {
            try
            {
                using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

                using SqlDataAdapter adaptador = new SqlDataAdapter(
                    "SELECT * FROM Clientes", conexion);

                DataTable tabla = new DataTable();

                adaptador.Fill(tabla);

                return tabla;
            }
            catch (SqlException ex)
            {
                throw new Exception("Error al obtener los clientes desde la base de datos: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Ocurrió un error al listar los clientes: " + ex.Message, ex);
            }
        }
       


        public int GuardarDeposito(Deposito deposito)
        {
            const string consulta = @"INSERT INTO Depositos (Nombre, Ubicacion, Observaciones)
                VALUES (@Nombre, @Ubicacion, @Observaciones)";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", deposito.Nombre);
            comando.Parameters.AddWithValue("@Ubicacion", deposito.Ubicacion);
            comando.Parameters.AddWithValue("@Observaciones", deposito.Observaciones);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public DataTable ListarDepositosTabla()
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlDataAdapter adaptador = new SqlDataAdapter(
                "SELECT IdDeposito, Nombre, Ubicacion, Observaciones FROM Depositos ORDER BY IdDeposito", conexion);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            return tabla;
        }

        public List<Deposito> ListarDepositos()
        {
            var depositos = new List<Deposito>();
            const string consulta = @"SELECT IdDeposito, Nombre, Ubicacion, Observaciones
                FROM Depositos ORDER BY Nombre";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(consulta, conexion);
            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                depositos.Add(new Deposito
                {
                    Id = Convert.ToInt32(lector["IdDeposito"]),
                    Nombre = Convert.ToString(lector["Nombre"]) ?? "",
                    Ubicacion = Convert.ToString(lector["Ubicacion"]) ?? "",
                    Observaciones = Convert.ToString(lector["Observaciones"]) ?? ""
                });
            }
            return depositos;
        }

        public int ModificarDeposito(Deposito deposito)
        {
            const string consulta = @"UPDATE Depositos SET Nombre=@Nombre, Ubicacion=@Ubicacion,
                Observaciones=@Observaciones WHERE IdDeposito=@IdDeposito";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdDeposito", deposito.Id);
            comando.Parameters.AddWithValue("@Nombre", deposito.Nombre);
            comando.Parameters.AddWithValue("@Ubicacion", deposito.Ubicacion);
            comando.Parameters.AddWithValue("@Observaciones", deposito.Observaciones);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public int EliminarDeposito(int idDeposito)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(
                "DELETE FROM Depositos WHERE IdDeposito=@IdDeposito", conexion);
            comando.Parameters.AddWithValue("@IdDeposito", idDeposito);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }


        public int GuardarEquipo(Equipo equipo)
        {
            const string consulta = @"INSERT INTO Equipos
                (Nombre, Tipo, Estado, IdDeposito, Observaciones, EsIndividual, Cantidad, NumeroSerie)
                VALUES (@Nombre, @Tipo, @Estado, @IdDeposito, @Observaciones, @EsIndividual, @Cantidad, @NumeroSerie)";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@Nombre", equipo.Nombre);
            comando.Parameters.AddWithValue("@Tipo", equipo.Tipo);
            comando.Parameters.AddWithValue("@Estado", equipo.Estado);
            comando.Parameters.AddWithValue("@IdDeposito", equipo.DepositoId);
            comando.Parameters.AddWithValue("@Observaciones", equipo.Observaciones);
            comando.Parameters.AddWithValue("@EsIndividual", equipo.EsIndividual);
            comando.Parameters.AddWithValue("@Cantidad", equipo.Cantidad);
            comando.Parameters.AddWithValue("@NumeroSerie", equipo.NumeroSerie);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public DataTable ListarEquipos()
        {
            const string consulta = @"SELECT e.IdEquipo, e.Nombre, e.Tipo, e.Estado,
                e.IdDeposito, d.Nombre AS Deposito, e.Observaciones, e.EsIndividual
                FROM Equipos e
                INNER JOIN Depositos d ON e.IdDeposito = d.IdDeposito
                ORDER BY e.IdEquipo";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);
            return tabla;
        }

        public int ModificarEquipo(Equipo equipo)
        {
            const string consulta = @"UPDATE Equipos SET Nombre=@Nombre, Tipo=@Tipo,
                Estado=@Estado, IdDeposito=@IdDeposito, Observaciones=@Observaciones
                WHERE IdEquipo=@IdEquipo";
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdEquipo", equipo.Id);
            comando.Parameters.AddWithValue("@Nombre", equipo.Nombre);
            comando.Parameters.AddWithValue("@Tipo", equipo.Tipo);
            comando.Parameters.AddWithValue("@Estado", equipo.Estado);
            comando.Parameters.AddWithValue("@IdDeposito", equipo.DepositoId);
            comando.Parameters.AddWithValue("@Observaciones", equipo.Observaciones);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public int EliminarEquipo(int idEquipo)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);
            using SqlCommand comando = new SqlCommand(
                "DELETE FROM Equipos WHERE IdEquipo=@IdEquipo", conexion);
            comando.Parameters.AddWithValue("@IdEquipo", idEquipo);
            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public void GuardarSolicitud(SolicitudAlquiler solicitud)
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @"INSERT INTO SolicitudesAlquiler
                                  (NombreCliente, NombreEvento, FechaSolicitud, FechaInicio, FechaFin, Descripcion, Estado)
                                  VALUES
                                  (@NombreCliente, @NombreEvento, @FechaSolicitud, @FechaInicio, @FechaFin, @Descripcion, @Estado)";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@NombreCliente", solicitud.NombreCliente);
                comando.Parameters.AddWithValue("@NombreEvento", solicitud.NombreEvento);
                comando.Parameters.AddWithValue("@FechaSolicitud", solicitud.FechaSolicitud);
                comando.Parameters.AddWithValue("@FechaInicio", solicitud.FechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", solicitud.FechaFin);
                comando.Parameters.AddWithValue("@Descripcion", solicitud.Descripcion);
                comando.Parameters.AddWithValue("@Estado", solicitud.Estado);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public void ModificarSolicitud(SolicitudAlquiler solicitud)
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @"UPDATE SolicitudesAlquiler
                            SET NombreCliente = @NombreCliente,
                                NombreEvento = @NombreEvento,
                                FechaInicio = @FechaInicio,
                                FechaFin = @FechaFin,
                                Descripcion = @Descripcion,
                                Estado = @Estado
                            WHERE IdSolicitud = @IdSolicitud";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@NombreCliente", solicitud.NombreCliente);
                comando.Parameters.AddWithValue("@NombreEvento", solicitud.NombreEvento);
                comando.Parameters.AddWithValue("@FechaInicio", solicitud.FechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", solicitud.FechaFin);
                comando.Parameters.AddWithValue("@Descripcion", solicitud.Descripcion);
                comando.Parameters.AddWithValue("@Estado", solicitud.Estado);
                comando.Parameters.AddWithValue("@IdSolicitud", solicitud.IdSolicitud);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        public bool EliminarSolicitud(int idSolicitud)
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @"SELECT IdContratacion
                            FROM Contrataciones
                            WHERE IdSolicitud = @IdSolicitud";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                conexion.Open();

                object resultado = comando.ExecuteScalar();

                if (resultado != null)
                {
                    return false;
                }

                consulta = @"DELETE FROM SolicitudesAlquiler
                     WHERE IdSolicitud = @IdSolicitud";

                comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@IdSolicitud", idSolicitud);

                comando.ExecuteNonQuery();

                return true;
            }
        }

        public DataTable ListarSolicitudes()
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"SELECT IdSolicitud, NombreCliente, NombreEvento, FechaSolicitud, FechaInicio, FechaFin, Descripcion, Estado
                              FROM SolicitudesAlquiler WHERE Estado = 'Pendiente'";

            using SqlCommand comando = new SqlCommand(consulta, conexion);
            using SqlDataAdapter adaptador = new SqlDataAdapter(comando);

            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);

            return tabla;
        }
        public DataTable ListarSolicitudesAprobadas()
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @"SELECT IdSolicitud, NombreCliente, NombreEvento,FechaInicio, FechaFin
                            FROM SolicitudesAlquiler WHERE Estado = 'Aprobada' AND IdSolicitud NOT IN (SELECT IdSolicitud FROM Contrataciones)";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                return tabla;
            }
        }
        public DataTable ListarEquiposDisponibles()
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @"SELECT IdEquipo, Nombre, Cantidad FROM Equipos WHERE Cantidad > 0";
                SqlDataAdapter conector = new SqlDataAdapter(consulta,conexion);
                DataTable tabla = new DataTable();
                conector.Fill(tabla);
                return tabla;

            }
        }
        public int GuardarContratacion(Contratacion contratacion)
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @" INSERT INTO Contrataciones (IdSolicitud, FechaContratacion, FechaInicio, FechaFin, NombreCliente, NombreEvento)
                                  VALUES
                                  (@IdSolicitud, @FechaContratacion, @FechaInicio, @FechaFin, @NombreCliente, @NombreEvento);
                                  SELECT SCOPE_IDENTITY();";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@IdSolicitud", contratacion.IdSolicitud);
                comando.Parameters.AddWithValue("@FechaContratacion", contratacion.FechaContratacion);
                comando.Parameters.AddWithValue("@FechaInicio", contratacion.FechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", contratacion.FechaFin);
                comando.Parameters.AddWithValue("@NombreCliente", contratacion.NombreCliente);
                comando.Parameters.AddWithValue("@NombreEvento", contratacion.NombreEvento);

                conexion.Open();

                int idContratacion = Convert.ToInt32(comando.ExecuteScalar());

                return idContratacion;
            }
        }
        public void GuardarDetalleContratacion(DetalleContratacion detalle)
        {
            using (SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING))
            {
                string consulta = @" INSERT INTO DetalleContratacion(IdContratacion, IdEquipo, Cantidad, PrecioUnitario)
                                  VALUES
                                  (@IdContratacion, @IdEquipo, @Cantidad, @PrecioUnitario)";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@IdContratacion", detalle.IdContratacion);
                comando.Parameters.AddWithValue("@IdEquipo", detalle.IdEquipo);
                comando.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                comando.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        public DataTable ListarContratacionesPendientesDevolucion()
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"SELECT IdContratacion,NombreEvento + ' - ' + NombreCliente AS Descripcion,FechaInicio, FechaFin
                              FROM Contrataciones C WHERE EXISTS(SELECT 1 FROM DetalleContratacion DC WHERE DC.IdContratacion = C.IdContratacion
                              AND DC.Cantidad > ISNULL((SELECT SUM(DD.CantidadDevuelta) FROM DetalleDevolucion DD INNER JOIN Devoluciones D
                              ON DD.IdDevolucion = D.IdDevolucion WHERE D.IdContratacion = C.IdContratacion AND DD.IdEquipo = DC.IdEquipo), 0))";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);

            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);

            return tabla;
        }

        public DataTable ListarEquiposContratados(int idContratacion)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"SELECT DC.IdEquipo, E.Nombre, DC.Cantidad - ISNULL((SELECT SUM(DD.CantidadDevuelta)
                              FROM DetalleDevolucion DD INNER JOIN Devoluciones D ON DD.IdDevolucion = D.IdDevolucion
                              WHERE D.IdContratacion = DC.IdContratacion AND DD.IdEquipo = DC.IdEquipo), 0) AS Cantidad FROM DetalleContratacion DC
                              INNER JOIN Equipos E ON DC.IdEquipo = E.IdEquipo WHERE DC.IdContratacion = @IdContratacion
                              AND DC.Cantidad > ISNULL((SELECT SUM(DD.CantidadDevuelta) FROM DetalleDevolucion DD INNER JOIN Devoluciones D
                              ON DD.IdDevolucion = D.IdDevolucion WHERE D.IdContratacion = DC.IdContratacion AND DD.IdEquipo = DC.IdEquipo), 0)";

            SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@IdContratacion", idContratacion);

            SqlDataAdapter adaptador = new SqlDataAdapter(comando);

            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);

            return tabla;
        }
        public int GuardarDevolucion(Devolucion devolucion)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"INSERT INTO Devoluciones
                       (IdContratacion, FechaDevolucion, Observaciones)
                       VALUES
                       (@IdContratacion, @FechaDevolucion, @Observaciones);
                       SELECT SCOPE_IDENTITY();";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@IdContratacion", devolucion.IdContratacion);
            comando.Parameters.AddWithValue("@FechaDevolucion", devolucion.FechaDevolucion);
            comando.Parameters.AddWithValue("@Observaciones", devolucion.Observaciones);

            conexion.Open();

            int idDevolucion = Convert.ToInt32(comando.ExecuteScalar());

            return idDevolucion;
        }
        public void GuardarDetalleDevolucion(DetalleDevolucion detalle)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"INSERT INTO DetalleDevolucion(IdDevolucion, IdEquipo, CantidadDevuelta, CantidadDanada, Observaciones)
                              VALUES (@IdDevolucion, @IdEquipo, @CantidadDevuelta, @CantidadDanada, @Observaciones)";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@IdDevolucion", detalle.IdDevolucion);
            comando.Parameters.AddWithValue("@IdEquipo", detalle.IdEquipo);
            comando.Parameters.AddWithValue("@CantidadDevuelta", detalle.CantidadDevuelta);
            comando.Parameters.AddWithValue("@CantidadDanada", detalle.CantidadDanada);
            comando.Parameters.AddWithValue("@Observaciones", detalle.Observaciones);

            conexion.Open();
            comando.ExecuteNonQuery();
        }
        public DataTable ListarContratacionesPendientesPago()
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"SELECT C.IdContratacion,C.NombreEvento + ' - ' + C.NombreCliente AS Descripcion,C.FechaInicio, C.FechaFin,
                              (SELECT SUM(DC.Cantidad * DC.PrecioUnitario) FROM DetalleContratacion DC WHERE DC.IdContratacion = C.IdContratacion) AS ImporteTotal
                              FROM Contrataciones C WHERE C.EstadoPago = 'Pendiente'";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            SqlDataAdapter adaptador = new SqlDataAdapter(comando);

            DataTable tabla = new DataTable();
            adaptador.Fill(tabla);

            return tabla;
        }
        public void GuardarPago(Pago pago)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"INSERT INTO Pagos
                       (IdContratacion, Importe, FechaPago, MetodoPago, Observaciones)
                       VALUES
                       (@IdContratacion, @Importe, @FechaPago, @MetodoPago, @Observaciones)";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@IdContratacion", pago.IdContratacion);
            comando.Parameters.AddWithValue("@Importe", pago.Importe);
            comando.Parameters.AddWithValue("@FechaPago", pago.FechaPago);
            comando.Parameters.AddWithValue("@MetodoPago", pago.MetodoPago);
            comando.Parameters.AddWithValue("@Observaciones", pago.Observaciones);

            conexion.Open();
            comando.ExecuteNonQuery();
        }
        public void ActualizarEstadoPago(int idContratacion)
        {
            using SqlConnection conexion = new SqlConnection(Constantes.CONNECTION_STRING);

            string consulta = @"UPDATE Contrataciones
                       SET EstadoPago = 'Pagada'
                       WHERE IdContratacion = @IdContratacion";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@IdContratacion", idContratacion);

            conexion.Open();
            comando.ExecuteNonQuery();
        }
    }
}

