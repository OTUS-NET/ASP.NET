import { Card, Col, Row } from 'react-bootstrap'
import { Link } from 'react-router-dom'
import { useAppSelector } from '../app/hooks'
import withPageLayout from '../hoc/withPageLayout'

function HomePageContent() {
  const currentUser = useAppSelector((state) => state.auth.currentUser)

  return (
    <>
      <p className="lead">
        {currentUser
          ? `Рады снова видеть вас, ${currentUser.name}!`
          : 'Небольшое приложение, в котором маршрутизация и состояние работают вместе.'}
      </p>
      <Row className="g-3 my-3">
        <Col md={6}>
          <Card className="feature-card h-100">
            <Card.Body>
              <Card.Title>Маршруты</Card.Title>
              <Card.Text className="text-secondary">
                Отдельные страницы, навигация и обработка неизвестного адреса.
              </Card.Text>
            </Card.Body>
          </Card>
        </Col>
        <Col md={6}>
          <Card className="feature-card h-100">
            <Card.Body>
              <Card.Title>Redux</Card.Title>
              <Card.Text className="text-secondary">
                Данные текущего пользователя доступны всему интерфейсу.
              </Card.Text>
            </Card.Body>
          </Card>
        </Col>
      </Row>
      {!currentUser && (
        <div className="d-flex flex-wrap gap-2 mt-4">
          <Link className="btn btn-primary" to="/login">
            Войти
          </Link>
          <Link className="btn btn-outline-primary" to="/register">
            Создать аккаунт
          </Link>
        </div>
      )}
    </>
  )
}

export default withPageLayout(HomePageContent, {
  title: 'Главная страница',
  description: 'Маршрутизация и централизованное состояние на React.',
  width: 'wide',
})