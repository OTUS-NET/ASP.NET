import { Button, Container, Nav, Navbar } from 'react-bootstrap'
import { Link, NavLink, useNavigate } from 'react-router-dom'
import { useAppDispatch, useAppSelector } from '../app/hooks'
import { signOut } from '../app/authSlice'

function SiteNavbar() {
  const currentUser = useAppSelector((state) => state.auth.currentUser)
  const dispatch = useAppDispatch()
  const navigate = useNavigate()

  function handleSignOut() {
    dispatch(signOut())
    navigate('/login')
  }

  return (
    <Navbar expand="lg" className="site-navbar" data-bs-theme="light">
      <Container>
        <Navbar.Brand as={Link} to="/" className="fw-bold">
          Route<span className="brand-accent">State</span>
        </Navbar.Brand>
        <Navbar.Toggle aria-controls="main-navigation" />
        <Navbar.Collapse id="main-navigation">
          <Nav className="me-auto">
            <Nav.Link as={NavLink} to="/" end>
              Главная
            </Nav.Link>
          </Nav>
          {currentUser ? (
            <div className="d-flex align-items-center gap-3 mt-3 mt-lg-0">
              <span className="small text-secondary">{currentUser.name}</span>
              <Button variant="outline-primary" size="sm" onClick={handleSignOut}>
                Выйти
              </Button>
            </div>
          ) : (
            <Nav className="align-items-lg-center gap-lg-2">
              <Nav.Link as={NavLink} to="/login">
                Войти
              </Nav.Link>
              <Link className="btn btn-primary btn-sm" to="/register">
                Создать аккаунт
              </Link>
            </Nav>
          )}
        </Navbar.Collapse>
      </Container>
    </Navbar>
  )
}

export default SiteNavbar