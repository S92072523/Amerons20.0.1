import { useMemo } from 'react';
import { ADMIN_SECTIONS } from '../config/adminSections';
import { sectionData } from '../data/dashboardData';

export const useAdminSections = (activeSectionId) => {
  const activeSection = useMemo(() => {
    return ADMIN_SECTIONS.find((section) => section.id === activeSectionId) || ADMIN_SECTIONS[0];
  }, [activeSectionId]);

  const payload = useMemo(() => {
    const data = sectionData[activeSection.id] ?? { tableRows: [], commentary: '' };
    return {
      ...activeSection,
      commentary: data.commentary,
      tableRows: data.tableRows,
    };
  }, [activeSection]);

  return {
    sections: ADMIN_SECTIONS,
    activeSection,
    payload,
  };
};
