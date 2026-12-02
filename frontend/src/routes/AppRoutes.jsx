import { lazy } from 'react'
import { Route, Routes } from 'react-router-dom'
import MainLayout from '@/components/layout/MainLayout/MainLayout'
import ScrollToTop from './ScrollToTop'

const HomePage = lazy(() => import('@/pages/HomePage/HomePage'))
const ServicesPage = lazy(() => import('@/pages/ServicesPage/ServicesPage'))
const ServiceDetailPage = lazy(() => import('@/pages/ServiceDetailPage/ServiceDetailPage'))
const TeamPage = lazy(() => import('@/pages/TeamPage/TeamPage'))
const RoleProfilePage = lazy(() => import('@/pages/RoleProfilePage/RoleProfilePage'))
const BlogPage = lazy(() => import('@/pages/BlogPage/BlogPage'))
const ArticlePage = lazy(() => import('@/pages/ArticlePage/ArticlePage'))
const ContactPage = lazy(() => import('@/pages/ContactPage/ContactPage'))
const PrivacyPage = lazy(() => import('@/pages/LegalPages/PrivacyPage'))
const TermsPage = lazy(() => import('@/pages/LegalPages/TermsPage'))
const NotFoundPage = lazy(() => import('@/pages/NotFoundPage/NotFoundPage'))

export default function AppRoutes() {
  return (
    <>
      <ScrollToTop />
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/servicios" element={<ServicesPage />} />
          <Route path="/servicios/:slug" element={<ServiceDetailPage />} />
          <Route path="/equipo" element={<TeamPage />} />
          <Route path="/equipo/:rol" element={<RoleProfilePage />} />
          <Route path="/blog" element={<BlogPage />} />
          <Route path="/blog/:slug" element={<ArticlePage />} />
          <Route path="/contacto" element={<ContactPage />} />
          <Route path="/privacidad" element={<PrivacyPage />} />
          <Route path="/terminos" element={<TermsPage />} />
          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </>
  )
}
