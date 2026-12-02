import { lazy } from 'react'
import { Route, Routes } from 'react-router-dom'
import MainLayout from '@/components/layout/MainLayout/MainLayout'
import ScrollToTop from './ScrollToTop'

const HomePage = lazy(() => import('@/pages/HomePage/HomePage'))
const ServicesPage = lazy(() => import('@/pages/ServicesPage/ServicesPage'))
const ServiceDetailPage = lazy(() => import('@/pages/ServiceDetailPage/ServiceDetailPage'))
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
          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </>
  )
}
