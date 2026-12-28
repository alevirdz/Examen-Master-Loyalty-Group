import axios from 'axios';

interface ProblemDetails {
  title?: string;
  errors?: Record<string, string[]>;
}

export function getErrorMessage(error: unknown): string {
  if (!axios.isAxiosError(error)) {
    return 'Ocurrió un error inesperado';
  }

  if (!error.response || error.response.status >= 500) {
    return 'No se pudo conectar con el servidor, intenta de nuevo';
  }

  if (error.response.status === 403) {
    return 'No tienes permiso para realizar esta acción';
  }

  const problem = error.response.data as ProblemDetails;

  if (problem.errors) {
    return 'Revisa los datos capturados';
  }

  return problem.title ?? 'No se pudo completar la acción';
}
