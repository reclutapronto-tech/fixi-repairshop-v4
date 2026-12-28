import { useMutation, useQuery } from '@tanstack/react-query'
import { toast } from 'sonner'
import { authApi, billingApi } from '../../api/endpoints'
import { errorMessage } from '../../api/http'
import { AccountReminderCard } from '../../components/layout/AccountReminderCard'

export const SUBSCRIPTION_KEY = ['billing', 'subscription'] as const

export function VerifyEmailAlert({ onDismiss }: { onDismiss: () => void }) {
  const config = useQuery({ queryKey: ['billing-config'], queryFn: billingApi.config, staleTime: 5 * 60_000 })
  const emailConfigured = config.data?.emailConfigured === true
  const resend = useMutation({
    mutationFn: authApi.resendVerification,
    onSuccess: () =>
      toast.success(
        emailConfigured
          ? 'Te enviamos un nuevo enlace. Revisa también la carpeta de spam.'
          : 'El correo todavía no está conectado en Fixi: el enlace quedó registrado como no enviado. Tu cuenta sigue funcionando.',
      ),
    onError: (err) => toast.error(errorMessage(err)),
  })
  return (
    <AccountReminderCard title="Confirma tu correo" tone="warning" onDismiss={onDismiss}>
      {emailConfigured ? (
        <>Confirma tu correo electrónico con el enlace que te enviamos para recibir avisos de pagos y recuperar tu contraseña.{' '}</>
      ) : (
        <>El correo todavía no está conectado en Fixi, así que el enlace de confirmación no se envió (queda como «No enviado»). Tu cuenta sigue funcionando; cuando el correo se conecte podrás confirmarlo.{' '}</>
      )}
      <button type="button" className="font-medium underline" disabled={resend.isPending} onClick={() => resend.mutate()}>
        {emailConfigured ? 'Reenviar enlace' : 'Intentar de nuevo'}
      </button>
    </AccountReminderCard>
  )
}
