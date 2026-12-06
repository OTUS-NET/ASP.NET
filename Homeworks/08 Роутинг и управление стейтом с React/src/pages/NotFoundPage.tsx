import { Link } from 'react-router-dom'
import withPageLayout from '../hoc/withPageLayout'

function NotFoundPageContent() {
  return (
    <div className="text-center">
      <p className="display-1 fw-bold text-primary mb-0">404</p>
      <p className="text-secondary">Страница не найдена или была перемещена.</p>
      <Link className="btn btn-primary" to="/">
        На главную
      </Link>
    </div>
  )
}

export default withPageLayout(NotFoundPageContent, {
  title: 'Упс, такой страницы нет',
  description: 'Проверьте адрес или вернитесь на главную.',
})