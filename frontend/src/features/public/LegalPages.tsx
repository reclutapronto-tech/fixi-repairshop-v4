import type { ReactNode } from 'react'
import { PublicFooter, PublicHeader } from './PricingPage'

const UPDATED = '28 de diciembre de 2026'

function Contact() {
  return <span>los canales publicados en este sitio</span>
}

function LegalPage({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="fx-public-shell">
      <PublicHeader />
      <main className="fx-legal-main">
        <article className="fx-legal-card">
          <p className="text-xs uppercase tracking-wide text-slate-500">Actualizado el {UPDATED}</p>
          <h1 className="text-2xl font-bold text-slate-900">{title}</h1>
          {children}
        </article>
      </main>
      <PublicFooter />
    </div>
  )
}

export function TermsPage() {
  return (
    <LegalPage title="Términos del servicio">
      <p>
        Fixi es un software de gestión para talleres de reparación en México que se ofrece por suscripción. Al crear una cuenta, aceptas estos términos en nombre
        propio y del taller que registras.
      </p>
      <h2>1. Cuenta y uso</h2>
      <p>
        Eres responsable de la veracidad de los datos cargados, de mantener la confidencialidad de tus contraseñas y de las acciones que realicen los usuarios que
        invites. No puedes usar el servicio para actividades ilícitas ni para enviar comunicaciones no solicitadas.
      </p>
      <h2>2. Prueba gratis, planes y pagos</h2>
      <p>
        Cada cuenta nueva incluye una prueba gratis con todos los módulos y sin tarjeta. Al terminar, la cuenta queda en modo consulta hasta que elijas un plan
        mensual. En México la suscripción se cobra mensualmente en pesos mexicanos (MXN) con Mercado Pago. La suscripción se cobra por adelantado cada mes y puedes cancelarla cuando
        quieras desde la sección Suscripción; la cancelación rige al final del período pagado y no se reintegran períodos parciales.
      </p>
      <h2>3. Cambios en el servicio</h2>
      <p>
        Podemos incorporar, modificar o retirar funciones. Te avisaremos con anticipación cuando un cambio afecte funciones que usas o el precio de tu plan.
      </p>
      <h2>4. Tus datos</h2>
      <p>
        Los datos que registras (clientes, equipos, órdenes, comprobantes) son de tu taller. Los tratamos según la Política de privacidad y puedes pedir una copia o
        su eliminación en cualquier momento.
      </p>
      <h2>5. Facturación comercial</h2>
      <p>
        Los documentos comerciales que genera Fixi son administrativos. Documento comercial sin validez fiscal. No constituye un CFDI. Cada taller es responsable de sus obligaciones fiscales ante el SAT.
      </p>
      <h2>6. Disponibilidad y responsabilidad</h2>
      <p>
        Trabajamos para que el servicio esté disponible y realizamos copias de seguridad diarias, pero no garantizamos un funcionamiento ininterrumpido. En la
        medida que permita la ley, nuestra responsabilidad se limita al monto pagado en los últimos tres meses.
      </p>
      <h2>7. Cambios y contacto</h2>
      <p>
        Si modificamos estos términos, lo informaremos dentro del servicio. Para consultas, contáctanos por <Contact />. Estos términos se rigen por las leyes de
        los Estados Unidos Mexicanos, sin perjuicio de los derechos que te otorguen las normas de protección al consumidor.
      </p>
    </LegalPage>
  )
}

export function PrivacyPage() {
  return (
    <LegalPage title="Política de privacidad">
      <p>
        Esta política explica qué datos trata Fixi y cómo los protege, de acuerdo con la Ley Federal de Protección de Datos Personales en Posesión de los
        Particulares (LFPDPPP) de México y su reglamento.
      </p>
      <h2>1. Qué datos tratamos</h2>
      <p>
        Datos de la cuenta (nombre, correo electrónico y datos del taller) y los datos que el taller carga sobre sus clientes, equipos, órdenes, pagos y comprobantes.
        También registramos datos técnicos de uso, como accesos y errores, para operar y proteger el servicio.
      </p>
      <h2>2. Para qué los usamos</h2>
      <p>
        Para prestar el servicio, enviar los avisos que el taller configura, cobrar la suscripción, brindar soporte y cumplir obligaciones legales. No vendemos
        datos personales.
      </p>
      <h2>3. Rol del taller</h2>
      <p>
        Respecto de los datos de sus clientes, cada taller es el responsable y Fixi actúa como encargado del tratamiento: los procesamos solo para prestar
        el servicio al taller.
      </p>
      <h2>4. Con quién los compartimos</h2>
      <p>
        Con proveedores necesarios para operar: alojamiento, envío de correos electrónicos y mensajes, y cobro de la suscripción (Mercado Pago en México). Cada uno recibe solo lo necesario para su función. Algunos de ellos procesan datos fuera de
        tu país, con las garantías que exige la normativa aplicable.
      </p>
      <h2>5. Seguridad y conservación</h2>
      <p>
        Usamos conexiones cifradas, contraseñas protegidas, separación de datos por taller y copias de seguridad diarias. Conservamos los datos mientras la cuenta
        esté activa y el tiempo que exijan las normas fiscales.
      </p>
      <h2>6. Tus derechos (ARCO)</h2>
      <p>
        Puedes acceder, rectificar, cancelar u oponerte al tratamiento de tus datos personales, así como revocar tu consentimiento, escribiéndonos por <Contact />.
        Si consideras que tu derecho a la protección de datos personales ha sido vulnerado, puedes acudir ante la autoridad mexicana de protección de datos personales.
      </p>
    </LegalPage>
  )
}
