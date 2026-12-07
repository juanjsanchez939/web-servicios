import { useState } from 'react'
import { flushSync } from 'react-dom'
import { Link } from 'react-router-dom'
import { Button, Checkbox, Input, Select, Textarea, Toast } from '@/components/ui'
import { SERVICE_OPTIONS } from '@/data/services'
import { ApiError } from '@/services/apiClient'
import { submitContact } from '@/services/contactService'
import { validateContact } from '@/utils/validators'
import { useToast } from '@/hooks/useToast'
import styles from './ContactForm.module.css'

const INITIAL = {
  name: '',
  email: '',
  company: '',
  service: '',
  message: '',
  consent: false,
}

function getContactFieldErrors(error) {
  const fieldErrors = {}
  if (!(error instanceof ApiError) || error.status !== 400) return fieldErrors

  for (const field of Object.keys(INITIAL)) {
    const messages = error.fieldErrors?.[field]
    if (!Array.isArray(messages)) continue

    const message = messages.find((item) => typeof item === 'string' && item.trim())
    if (message) fieldErrors[field] = message
  }

  return fieldErrors
}

export default function ContactForm() {
  const [values, setValues] = useState(INITIAL)
  const [errors, setErrors] = useState({})
  const [isSubmitting, setIsSubmitting] = useState(false)
  const { toast, showToast, hideToast } = useToast()

  function update(field) {
    return (event) => {
      const value = field === 'consent' ? event.target.checked : event.target.value
      setValues((current) => ({ ...current, [field]: value }))
      setErrors((current) => ({ ...current, [field]: undefined }))
    }
  }

  function showFieldErrors(form, fieldErrors) {
    flushSync(() => {
      setIsSubmitting(false)
      setErrors(fieldErrors)
    })
    form.querySelector('[aria-invalid="true"]')?.focus()
  }

  async function onSubmit(event) {
    event.preventDefault()
    if (isSubmitting) return

    const form = event.currentTarget
    const result = validateContact(values)

    if (!result.valid) {
      showFieldErrors(form, result.errors)
      showToast({
        tone: 'error',
        title: 'Revisa los campos marcados',
        message: 'Faltan datos para poder responderte.',
      })
      return
    }

    setErrors({})
    setIsSubmitting(true)

    try {
      await submitContact(values)
      setValues(INITIAL)
      showToast({
        tone: 'success',
        title: 'Mensaje enviado',
        message: 'Te respondemos en menos de 24 horas laborables.',
      })
    } catch (error) {
      const fieldErrors = getContactFieldErrors(error)
      const hasFieldErrors = Object.keys(fieldErrors).length > 0
      if (hasFieldErrors) showFieldErrors(form, fieldErrors)

      showToast({
        tone: 'error',
        title: hasFieldErrors ? 'Revisa los campos marcados' : 'No pudimos enviar el mensaje',
        message: error.message,
      })
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <>
      <form className={styles.form} method="post" onSubmit={onSubmit} noValidate>
        <div className={styles.row}>
          <Input
            label="Nombre"
            name="name"
            placeholder="Tu nombre"
            value={values.name}
            onChange={update('name')}
            error={errors.name}
            disabled={isSubmitting}
            required
          />
          <Input
            label="Email"
            name="email"
            type="email"
            placeholder="tu@empresa.com"
            value={values.email}
            onChange={update('email')}
            error={errors.email}
            disabled={isSubmitting}
            required
          />
        </div>

        <Input
          label="Empresa"
          name="company"
          placeholder="Nombre de la empresa"
          value={values.company}
          onChange={update('company')}
          error={errors.company}
          disabled={isSubmitting}
        />

        <Select
          label="Servicio"
          name="service"
          placeholder="Seleccioná un servicio"
          options={SERVICE_OPTIONS}
          value={values.service}
          onChange={update('service')}
          error={errors.service}
          disabled={isSubmitting}
          required
        />

        <Textarea
          label="Mensaje"
          name="message"
          placeholder="Cuéntanos el contexto, el alcance y los plazos."
          value={values.message}
          onChange={update('message')}
          error={errors.message}
          disabled={isSubmitting}
          required
        />

        <Checkbox
          name="consent"
          checked={values.consent}
          onChange={update('consent')}
          error={errors.consent}
          disabled={isSubmitting}
          label={
            <>
              Acepto la <Link to="/privacidad">política de privacidad</Link> y el tratamiento de mis
              datos para responder esta consulta.
            </>
          }
        />

        <Button type="submit" disabled={isSubmitting} className={styles.submit}>
          {isSubmitting ? 'Enviando…' : 'Enviar mensaje'}
        </Button>
      </form>

      <Toast
        open={Boolean(toast)}
        tone={toast?.tone}
        title={toast?.title}
        message={toast?.message}
        onClose={hideToast}
      />
    </>
  )
}
