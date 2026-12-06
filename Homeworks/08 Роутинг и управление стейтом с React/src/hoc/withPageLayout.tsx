import type { ComponentType } from 'react'
import { Col, Container, Row } from 'react-bootstrap'

interface PageLayoutOptions {
  title: string
  description: string
  width?: 'narrow' | 'wide'
}

function withPageLayout<Props extends object>(
  PageContent: ComponentType<Props>,
  { title, description, width = 'narrow' }: PageLayoutOptions,
) {
  function PageWithLayout(props: Props) {
    return (
      <Container className="page-container py-5">
        <Row className="justify-content-center">
          <Col xs={12} lg={width === 'wide' ? 9 : 6}>
            <section className="page-card">
              <header className="page-header mb-4">
                <p className="eyebrow mb-2">React · Учебный проект</p>
                <h1 className="h2 mb-2">{title}</h1>
                <p className="text-secondary mb-0">{description}</p>
              </header>
              <PageContent {...props} />
            </section>
          </Col>
        </Row>
      </Container>
    )
  }

  PageWithLayout.displayName = `withPageLayout(${PageContent.displayName ?? PageContent.name ?? 'Page'})`

  return PageWithLayout
}

export default withPageLayout