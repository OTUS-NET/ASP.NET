import { useState, type FormEvent } from 'react'
import { Alert, Button, Form } from 'react-bootstrap'
import { Link, useNavigate } from 'react-router-dom'
import { useAppDispatch } from '../app/hooks'
import { signIn } from '../app/authSlice'
import withPageLayout from '../hoc/withPageLayout'

function RegisterPageContent() {
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const dispatch = useAppDispatch()
  const navigate = useNavigate()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (password !== confirmPassword) {
      setError('Пароли не совпадают.')
      return
    }

    setError(null)
    dispatch(signIn({ name: name.trim(), email }))
    navigate('/', { replace: true })
  }

  return (
    <>
      <Alert variant="info" className="small">
        Демо-форма: пароль используется только для проверки полей и не сохраняется.
      </Alert>
      {error && <Alert variant="danger" role="alert">{error}</Alert>}
      <Form onSubmit={handleSubmit}>
        <Form.Group className="mb-3" controlId="register-name">
          <Form.Label>Имя</Form.Label>
          <Form.Control
            autoComplete="name"
            value={name}
            onChange={(event) => setName(event.target.value)}
            required
          />
        </Form.Group>
        <Form.Group className="mb-3" controlId="register-email">
          <Form.Label>Email</Form.Label>
          <Form.Control
            type="email"
            autoComplete="email"
            placeholder="name@example.com"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            required
          />
        </Form.Group>
        <Form.Group className="mb-3" controlId="register-password">
          <Form.Label>Пароль</Form.Label>
          <Form.Control
            type="password"
            autoComplete="new-password"
            minLength={8}
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
          <Form.Text className="text-secondary">Минимум 8 символов.</Form.Text>
        </Form.Group>
        <Form.Group className="mb-4" controlId="register-confirm-password">
          <Form.Label>Повторите пароль</Form.Label>
          <Form.Control
            type="password"
            autoComplete="new-password"
            value={confirmPassword}
            onChange={(event) => setConfirmPassword(event.target.value)}
            required
          />
        </Form.Group>
        <Button type="submit" className="w-100">
          Зарегистрироваться
        </Button>
      </Form>
      <p className="text-center text-secondary mt-4 mb-0">
        Уже зарегистрированы? <Link to="/login">Войти</Link>
      </p>
    </>
  )
}

export default withPageLayout(RegisterPageContent, {
  title: 'Создать аккаунт',
  description: 'Заполните форму — пароль не покидает страницу.',
})