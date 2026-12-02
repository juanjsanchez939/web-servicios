import { useState } from 'react'
import { Link } from 'react-router-dom'
import { Button, Checkbox, Input, Select, Textarea, Toast } from '@/components/ui'
import { SERVICE_OPTIONS } from '@/data/services'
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

export default function ContactForm() {
  const [values, setValues] = useState(INITIAL)
  const [errors, setErrors] = useState({})
  const [status, setStatus] = useState('idle')
  const { toast, showToast, hideToast } = useToast()

  function update(field) {
    return (event) => {
      const value = field === 'consent' ? event.target.checked : event.target.value
      setValues((current) => ({ ...current, [field]: value }))
      setErrors((current) => ({ ...current, [field]: undefined }))
    }
  }

  async function onSubmit(event) {
    event.preventDefault()

    const result = validateContact(values)
    setErrors(result.errors)

    if (!result.valid) {
      showToast({
        tone: 'error',
        title: 'Revisa los campos marcados',
        message: 'Faltan datos para poder responderte.',
      })
      return
    }

    setStatus('loading')

    try {
      await submitContact(values)
      setValues(INITIAL)
      setErrors({})
      showToast({
        tone: 'success',
        title: 'Mensaje enviado',
        message: 'Te respondemos en menos de 24 horas laborables.',
      })
    } catch (error) {
      showToast({
        tone: 'error',
        title: 'No pudimos enviar el mensaje',
        message: error.message,
      })
    } finally {
      setStatus('idle')
    }
  }

  return (
    <>
      <form className={styles.form} onSubmit={onSubmit} noValidate>
        <div className={styles.row}>
          <Input
            label="Nombre"
            name="name"
            placeholder="Tu nombre"
            value={values.name}
            onChange={update('name')}
            error={errors.name}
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
            required
          />
        </div>

        <Input
          label="Empresa"
          name="company"
          placeholder="Nombre de la empresa"
          value={values.company}
          onChange={update('company')}
        />

        <Select
          label="Servicio"
          name="service"
          placeholder="Seleccioná un servicio"
          options={SERVICE_OPTIONS}
          value={values.service}
          onChange={update('service')}
          error={errors.service}
          required
        />

        <Textarea
          label="Mensaje"
          name="message"
          placeholder="Cuéntanos el contexto, el alcance y los plazos."
          value={values.message}
          onChange={update('message')}
          error={errors.message}
          required
        />

        <Checkbox
          name="consent"
          checked={values.consent}
          onChange={update('consent')}
          error={errors.consent}
          label={
            <>
              Acepto la <Link to="/privacidad">política de privacidad</Link> y el tratamiento de mis
              datos para responder esta consulta.
            </>
          }
        />

        <Button type="submit" disabled={status === 'loading'} className={styles.submit}>
          {status === 'loading' ? 'Enviando…' : 'Enviar mensaje'}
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
