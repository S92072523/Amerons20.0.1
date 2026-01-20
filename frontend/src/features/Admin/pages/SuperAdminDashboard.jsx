// pages/SuperAdminDashboard.jsx
// Updated with AdminModeProvider and new config-based filtering
import { useEffect, useMemo, useState } from 'react';
import AdminLayout from '../layout/AdminLayout';
import Sidebar from '../components/Sidebar';
import TopBar from '../components/TopBar';
import SectionSummary from '../components/SectionSummary';
import ProtectedRoute from '../components/ProtectedRoute';
import { useSuperAdminAuth } from '../auth/SuperAdminAuthContext';
import { AdminModeProvider, useAdminMode } from '../context/AdminModeContext';
import { filterSectionsByMode, getQuickActions, getEndpoint } from '../config/adminConfigV3';

const Dashboard = () => {
  const [activeSectionId, setActiveSectionId] = useState('catalog');
  const [activeSubSectionId, setActiveSubSectionId] = useState('products'); // Default to products
  const [filterValue, setFilterValue] = useState('');
  const [dynamicData, setDynamicData] = useState({ columns: [], rows: null });
  const [activeQuickActionId, setActiveQuickActionId] = useState(null);
  const [refreshToken, setRefreshToken] = useState(0);

  const { mode } = useAdminMode();
  const { user, logout } = useSuperAdminAuth();

  // Filter sections based on mode
  const sections = useMemo(() => {
    return filterSectionsByMode(mode);
  }, [mode]);

  const activeSection = useMemo(() => {
    return sections.find((s) => s.id === activeSectionId) ?? sections[0] ?? null;
  }, [sections, activeSectionId]);

  const activeSubSection = useMemo(
    () =>
      activeSection?.subSections?.find((sub) => sub.id === activeSubSectionId) ?? null,
    [activeSection, activeSubSectionId]
  );

  const activeQuickActionLabel = useMemo(() => {
    if (!activeQuickActionId || !activeSubSection?.id) return null;
    const actions = getQuickActions(activeSubSection.id, mode);
    const match = actions.find((a) => a.id === activeQuickActionId);
    return match?.label ?? null;
  }, [activeQuickActionId, activeSubSection, mode]);

  const filteredRows = useMemo(() => {
    if (!activeSubSection) {
      // When no sub-category is selected, nothing should render below
      return [];
    }
    const sourceRows = dynamicData.rows ?? [];
    if (!filterValue) {
      return sourceRows;
    }
    const needle = filterValue.toLowerCase();

    // If we have dynamic columns, scan those values
    if (dynamicData.columns?.length) {
      return sourceRows.filter((row) =>
        dynamicData.columns.some((col) =>
          `${row[col.key] ?? ''}`.toLowerCase().includes(needle)
        )
      );
    }

    return sourceRows.filter((row) => {
      const target = `${row.name ?? ''} ${row.id ?? ''} ${row.owner ?? ''}`.toLowerCase();
      return target.includes(needle);
    });
  }, [filterValue, activeSubSection, dynamicData]);

  const handleSelectSection = (sectionId) => {
    const nextSection = sections.find((s) => s.id === sectionId);
    const nextSubId = nextSection?.subSections?.[0]?.id ?? null;
    const isSameSelection =
      sectionId === activeSectionId && (nextSubId ?? null) === (activeSubSectionId ?? null);
    setActiveSectionId(sectionId);
    setActiveSubSectionId(nextSubId);
    setFilterValue('');
    setDynamicData({ columns: [], rows: null });
    setActiveQuickActionId(null);
    if (isSameSelection) {
      setRefreshToken((token) => token + 1);
    }
  };

  const handleSelectSubSection = (subId) => {
    const isSameSubSection = subId === activeSubSectionId;
    setActiveSubSectionId(subId);
    setActiveQuickActionId(null); // clear previous quick action so data reloads for the new sub-section
    setFilterValue('');
    setDynamicData({ columns: [], rows: null });
    if (isSameSubSection) {
      setRefreshToken((token) => token + 1);
    }
  };

  // Keep a valid sub-section selected so contextual actions render reliably
  useEffect(() => {
    if (!activeSection?.subSections?.length) {
      setActiveSubSectionId(null);
      return;
    }
    setActiveSubSectionId((current) => {
      const stillValid = activeSection.subSections.some((sub) => sub.id === current);
      return stillValid ? current : activeSection.subSections[0].id;
    });
    setActiveQuickActionId(null);
  }, [activeSection]);

  // Fetch dynamic data using endpoint from config
  useEffect(() => {
    // Get endpoint from the sub-section config
    const endpoint = activeSubSection?.id ? getEndpoint(activeSubSection.id) : null;
    
    if (!endpoint) {
      setDynamicData({ columns: [], rows: null });
      return;
    }

    // reset before fetching new data to avoid showing stale rows from previous sub-sections
    setDynamicData({ columns: [], rows: [] });

    let isCancelled = false;
    const fetchData = async () => {
      try {
        const res = await fetch(`${import.meta.env.VITE_API_BASE_URL}${endpoint}`);
        if (!res.ok) throw new Error(`Failed to load data (${res.status})`);
        const data = await res.json();
        if (!isCancelled) {
          setDynamicData({
            columns: data.columns ?? [],
            rows: data.rows ?? [],
          });
        }
      } catch (err) {
        console.error(err);
        if (!isCancelled) {
          setDynamicData({ columns: [], rows: [] });
        }
      }
    };

    fetchData();
    return () => {
      isCancelled = true;
    };
  }, [activeSubSection, activeQuickActionId, refreshToken]);

  return (
    <AdminLayout
      sidebar={
        <Sidebar
          sections={sections}
          activeSectionId={activeSectionId}
          onSelectSection={handleSelectSection}
          user={user}
          onLogout={logout}
        />
      }
      header={
        <TopBar
          activeSection={activeSection}
          activeSubSection={activeSubSection}
          onSelectSubSection={handleSelectSubSection}
          onFilterChange={setFilterValue}
          onQuickActionSelect={setActiveQuickActionId}
          // Pass the full, unfiltered dataset to TopBar so export/print
          // actions include the whole table with headings.
          rows={dynamicData.rows ?? []}
          columns={dynamicData.columns}
          tableTitle={activeQuickActionLabel ?? (activeSubSection?.label || '')}
        />
      }
    >
      {/* Only render table area when a sub-category is active */}
      {activeSubSection && (
        <SectionSummary
          activeSubSection={activeSubSection}
          activeQuickActionLabel={activeQuickActionLabel}
          commentary={activeSubSection?.description || ''}
          rows={filteredRows}
          columns={dynamicData.columns}
          onDataChange={() => setRefreshToken((t) => t + 1)}
        />
      )}
    </AdminLayout>
  );
};

const SuperAdminDashboard = () => (
  <ProtectedRoute>
    <AdminModeProvider>
      <Dashboard />
    </AdminModeProvider>
  </ProtectedRoute>
);

export default SuperAdminDashboard;
