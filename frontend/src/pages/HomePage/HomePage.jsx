import { useDocumentTitle } from '@/hooks/useDocumentTitle'
import HeroSection from './sections/HeroSection/HeroSection'
import ServicesPreviewSection from './sections/ServicesPreviewSection/ServicesPreviewSection'
import ConnectedServicesMap from './sections/ConnectedServicesMap/ConnectedServicesMap'
import WhyUsSection from './sections/WhyUsSection/WhyUsSection'
import ProjectsSection from './sections/ProjectsSection/ProjectsSection'
import TeamPreviewSection from './sections/TeamPreviewSection/TeamPreviewSection'
import BlogPreviewSection from './sections/BlogPreviewSection/BlogPreviewSection'
import StackBand from '@/components/sections/StackBand/StackBand'
import ProcessSection from '@/components/sections/ProcessSection/ProcessSection'
import CTABand from '@/components/sections/CTABand/CTABand'
import { PROCESS_STEPS } from '@/data/services'

export default function HomePage() {
  useDocumentTitle(
    'Estudio de producto',
    'Stack-Five: cinco especialistas en React, .NET, DevOps e IA. Diseñamos, construimos y desplegamos software que aguanta producción.',
  )

  return (
    <>
      <HeroSection />
      <StackBand />
      <ServicesPreviewSection />
      <ConnectedServicesMap />
      <WhyUsSection />
      <ProcessSection steps={PROCESS_STEPS} />
      <ProjectsSection />
      <TeamPreviewSection />
      <BlogPreviewSection />
      <CTABand />
    </>
  )
}
