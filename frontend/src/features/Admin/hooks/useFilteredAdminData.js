// hooks/useFilteredAdminData.js
// Hook that provides filtered sections, quick actions, row actions, and columns based on admin mode
import { useMemo } from 'react';
import { useAdminMode } from '../context/AdminModeContext';
import {
  getFilteredSections,
  getQuickActions,
  getRowActions,
  getColumnConfig,
  getEndpoint,
  getPrimaryCta,
  getTableTitle,
} from '../config/adminConfig';

/**
 * Hook to get filtered admin sections based on current mode
 * @param {string} activeSectionId - Currently active section ID
 * @returns {{
 *   sections: Array,
 *   activeSection: Object | null,
 *   mode: 'simple' | 'advanced',
 *   isAdvanced: boolean
 * }}
 */
export const useFilteredSections = (activeSectionId) => {
  const { mode, isAdvanced } = useAdminMode();

  const sections = useMemo(() => getFilteredSections(mode), [mode]);

  const activeSection = useMemo(() => {
    return sections.find((s) => s.id === activeSectionId) || sections[0] || null;
  }, [sections, activeSectionId]);

  return {
    sections,
    activeSection,
    mode,
    isAdvanced,
  };
};

/**
 * Hook to get filtered quick actions for a sub-section
 * @param {string} subSectionId
 * @returns {Array}
 */
export const useQuickActions = (subSectionId) => {
  const { mode } = useAdminMode();

  return useMemo(() => {
    if (!subSectionId) return [];
    return getQuickActions(subSectionId, mode);
  }, [subSectionId, mode]);
};

/**
 * Hook to get row actions for a sub-section
 * @param {string} subSectionId
 * @returns {Array}
 */
export const useRowActions = (subSectionId) => {
  const { mode } = useAdminMode();

  return useMemo(() => {
    if (!subSectionId) return [];
    return getRowActions(subSectionId, mode);
  }, [subSectionId, mode]);
};

/**
 * Hook to get column configuration for a sub-section
 * @param {string} subSectionId
 * @param {Array} apiColumns - Columns from API (fallback)
 * @returns {Array}
 */
export const useColumnConfig = (subSectionId, apiColumns = []) => {
  const { mode } = useAdminMode();

  return useMemo(() => {
    if (!subSectionId) return apiColumns;
    const config = getColumnConfig(subSectionId, mode);
    return config || apiColumns;
  }, [subSectionId, mode, apiColumns]);
};

/**
 * Hook to get all data for a sub-section (endpoint, CTA, title, etc.)
 * @param {string} subSectionId
 * @returns {{
 *   endpoint: string | null,
 *   primaryCta: Object | null,
 *   tableTitle: string,
 *   quickActions: Array,
 *   rowActions: Array
 * }}
 */
export const useSubSectionData = (subSectionId) => {
  const { mode } = useAdminMode();

  return useMemo(() => {
    if (!subSectionId) {
      return {
        endpoint: null,
        primaryCta: null,
        tableTitle: '',
        quickActions: [],
        rowActions: [],
      };
    }

    return {
      endpoint: getEndpoint(subSectionId),
      primaryCta: getPrimaryCta(subSectionId),
      tableTitle: getTableTitle(subSectionId),
      quickActions: getQuickActions(subSectionId, mode),
      rowActions: getRowActions(subSectionId, mode),
    };
  }, [subSectionId, mode]);
};

/**
 * Combined hook for complete admin section data
 * Use this in SuperAdminDashboard for a single source of truth
 */
export const useAdminSectionData = (activeSectionId, activeSubSectionId) => {
  const { mode, isAdvanced, toggleMode } = useAdminMode();

  const sections = useMemo(() => getFilteredSections(mode), [mode]);

  const activeSection = useMemo(() => {
    return sections.find((s) => s.id === activeSectionId) || sections[0] || null;
  }, [sections, activeSectionId]);

  const activeSubSection = useMemo(() => {
    if (!activeSection?.subSections?.length) return null;
    return (
      activeSection.subSections.find((sub) => sub.id === activeSubSectionId) ||
      activeSection.subSections[0] ||
      null
    );
  }, [activeSection, activeSubSectionId]);

  const subSectionData = useMemo(() => {
    const subId = activeSubSection?.id;
    if (!subId) {
      return {
        endpoint: null,
        primaryCta: null,
        tableTitle: '',
        quickActions: [],
        rowActions: [],
        columnConfig: null,
      };
    }

    return {
      endpoint: getEndpoint(subId),
      primaryCta: getPrimaryCta(subId),
      tableTitle: getTableTitle(subId) || activeSubSection.label,
      quickActions: getQuickActions(subId, mode),
      rowActions: getRowActions(subId, mode),
      columnConfig: getColumnConfig(subId, mode),
    };
  }, [activeSubSection, mode]);

  return {
    // Mode
    mode,
    isAdvanced,
    toggleMode,
    // Sections
    sections,
    activeSection,
    activeSubSection,
    // Sub-section data
    ...subSectionData,
  };
};
