import { useState, type FormEvent } from 'react'
import { Alert, Button, Form } from 'react-bootstrap'
import { Link, useNavigate } from 'react-router-dom'
import { useAppDispatch } from '../app/hooks'
import { signIn } from '../app/authSlice'
import withPageLayout from '../hoc/withPageLayout'

function LoginPageContent() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const dispatch = useAppDispatch()
  const navigate = useNavigate()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const name = email.split('@')[0] || email
    dispatch(signIn({ name, email }))
    navigate('/', { replace: true })
  }

  return (
    <>
      <Alert variant="info" className="small">
        Демо-форма: данные не проверяются сервером и не сохраняются.
      </Alert>
      <Form onSubmit={handleSubmit}>
        <Form.Group className="mb-3" controlId="login-email">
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
        <Form.Group className="mb-4" controlId="login-password">
          <Form.Label>Пароль</Form.Label>
          <Form.Control
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            required
          />
        </Form.Group>
        <Button type="submit" className="w-100">
          Войти
        </Button>
      </Form>
      <p className="text-center text-secondary mt-4 mb-0">
        Ещё нет аккаунта? <Link to="/register">Зарегистрироваться</Link>
      </p>
    </>
  )
}

export default withPageLayout(LoginPageContent, {
  title: 'С возвращением',
  description: 'Войдите, чтобы продолжить.',
})