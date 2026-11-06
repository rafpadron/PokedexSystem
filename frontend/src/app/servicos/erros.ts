import { HttpErrorResponse } from '@angular/common/http';

// Extrai as mensagens de erro da API. Formato esperado no 400: { "erros": ["msg1", "msg2"] }
export function extrairErros(err: unknown): string[] {
  if (err instanceof HttpErrorResponse) {
    if (err.status === 0) return ['Não foi possível conectar à API. Verifique se ela está rodando.'];
    if (err.status === 401) return ['Credenciais inválidas ou sessão expirada.'];
    if (err.status === 404) return ['Registro não encontrado.'];
    const erros = err.error?.erros;
    if (Array.isArray(erros) && erros.length) return erros;
    if (typeof err.error?.mensagem === 'string') return [err.error.mensagem];
  }
  return ['Ocorreu um erro inesperado.'];
}
