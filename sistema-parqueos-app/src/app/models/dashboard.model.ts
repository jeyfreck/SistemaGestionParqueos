import { IngresoVehiculo } from './ingreso.model';

export interface Respuesta<T> {
  exito: boolean;
  mensaje: string;
  datos: T;
  errores: string[];
}

export interface DashboardResumen {
  vehiculosIngresadosHoy: number;
  espaciosDisponibles: number;
  totalEspacios: number;
  facturacionDiaria: number;
  facturacionMensual: number;
  ingresosRecientes: IngresoVehiculo[];
}
