export function trackingWhatsAppUrl(
  whatsappNumber: string | null | undefined,
  customerName: string,
  orderCode: string,
  trackingUrl: string
): string | null {
  let digits = (whatsappNumber ?? '').replace(/\D/g, '')
  // Mexican numbers are often captured as 10 digits; wa.me needs the country code.
  if (digits.length === 10) digits = `52${digits}`
  if (digits.length < 11 || digits.length > 15 || !trackingUrl) return null

  const name = customerName.trim()
  const greeting = name ? `Hola ${name},` : 'Hola,'
  const message = `${greeting} aquí puedes ver el estatus de tu reparación ${orderCode}: ${trackingUrl}`
  return `https://wa.me/${digits}?text=${encodeURIComponent(message)}`
}
