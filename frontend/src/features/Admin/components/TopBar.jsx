// components/TopBar.jsx
// Updated TopBar with mode toggle and filtered quick actions
import { useMemo, useState } from 'react';
import { HiOutlinePrinter, HiOutlineCog6Tooth } from 'react-icons/hi2';
import { PiFilePdfBold } from 'react-icons/pi';
import { BsFileEarmarkExcel, BsToggleOn, BsToggleOff } from 'react-icons/bs';
import { useAdminMode } from '../context/AdminModeContext';
import { getQuickActions } from '../config/adminConfigV3';

const TopBar = ({
  activeSection,
  activeSubSection,
  onSelectSubSection,
  onFilterChange,
  onQuickActionSelect,
  // new props passed from parent
  rows = [],
  columns = [],
  tableTitle = '',
}) => {
  const [query, setQuery] = useState('');
  const { mode, toggleMode, isAdvanced } = useAdminMode();

  const subSections =
    activeSection && activeSection.subSections ? activeSection.subSections : [];

  const hasActiveSubSection = !!activeSubSection;

  const handleInput = (e) => {
    const value = e.target.value;
    setQuery(value);
    if (onFilterChange) onFilterChange(value);
  };

  const handleSubSectionClick = (subId) => {
    setQuery('');
    if (onFilterChange) onFilterChange('');
    if (onSelectSubSection) onSelectSubSection(subId);
  };

  const escapeHtml = (str) => {
    if (str === undefined || str === null) return '';
    return String(str)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#039;');
  };

  const buildHtmlTable = (rowsList = [], cols = [], title = '') => {
    // If no explicit columns provided, try to derive headers
    let headers = [];
    let keys = [];
    if (Array.isArray(cols) && cols.length > 0) {
      headers = cols.map((c) => c.label || c.key || c);
      keys = cols.map((c) => c.key || c.label);
    } else if (rowsList.length > 0) {
      const first = rowsList[0];
      keys = Object.keys(first).slice(0, 50); // limit wide objects
      headers = keys.map((k) => k);
    } else {
      headers = ['Entity', 'Status', 'Owner', 'Signal'];
      keys = ['name', 'status', 'owner', 'risk'];
    }

    const headerHtml = headers.map((h) => `<th>${escapeHtml(h)}</th>`).join('');

    const rowsHtml = (rowsList || []).map((r) => {
      const cells = keys.map((k) => {
        const val = r?.[k] ?? r?.[k.charAt(0).toUpperCase() + k.slice(1)] ?? '';
        return `<td>${escapeHtml(val)}</td>`;
      });
      return `<tr>${cells.join('')}</tr>`;
    }).join('');

    return `
      <div style="font-family: Arial, Helvetica, sans-serif; padding: 10px;">
        <h1 style="font-size:18px; margin-bottom:8px;">${escapeHtml(title)}</h1>
        <table border="1" cellspacing="0" cellpadding="6" style="border-collapse:collapse; width:100%; font-size:12px;">
          <thead><tr>${headerHtml}</tr></thead>
          <tbody>${rowsHtml}</tbody>
        </table>
      </div>`;
  };

  const openPrintableWindow = (html) => {
    const printWindow = window.open('', '_blank');
    if (!printWindow) {
      alert('Popup blocked. Allow popups for this site to print/export.');
      return null;
    }
    const doc = printWindow.document;
    doc.open();
    // copy existing stylesheet links so printed output keeps app styles
    const links = Array.from(document.querySelectorAll('link[rel="stylesheet"]'))
      .map((l) => `<link rel="stylesheet" href="${l.href}">`).join('\n');
    doc.write(`<!doctype html><html><head><meta charset="utf-8">${links}</head><body>${html}</body></html>`);
    doc.close();
    return printWindow;
  };

  const handlePrint = () => {
    // build printable HTML from rows/columns if available else try to find DOM
    if (rows && rows.length > 0) {
      const html = buildHtmlTable(rows, columns, tableTitle || activeSubSection?.label || 'Report');
      const w = openPrintableWindow(html);
      if (w) {
        // give browser a moment to load styles
        setTimeout(() => {
          w.focus();
          w.print();
        }, 300);
      }
      return;
    }

    // Fallback: try to locate section DOM and print it
    const sel = document.querySelector(`.super-admin-section[data-section-id="${activeSubSection?.id}"]`);
    if (sel) {
      const html = `<div>${sel.innerHTML}</div>`;
      const w = openPrintableWindow(html);
      if (w) setTimeout(() => { w.focus(); w.print(); }, 300);
      return;
    }

    // last resort: print current window
    window.print?.();
  };

  const convertRowsToCsv = (rowsList = [], cols = []) => {
    let keys = [];
    let headers = [];
    if (Array.isArray(cols) && cols.length > 0) {
      keys = cols.map((c) => c.key || c.label || c);
      headers = cols.map((c) => c.label || c.key || c);
    } else if (rowsList.length > 0) {
      keys = Object.keys(rowsList[0]);
      headers = keys;
    } else {
      headers = ['Entity', 'Status', 'Owner', 'Signal'];
      keys = ['name', 'status', 'owner', 'risk'];
    }

    const escapeCsv = (v) => {
      if (v === undefined || v === null) return '';
      const s = String(v).replace(/"/g, '""');
      return `"${s}"`;
    };

    const rowsCsv = rowsList.map((r) => keys.map((k) => {
      const val = r?.[k] ?? r?.[k.charAt(0).toUpperCase() + k.slice(1)] ?? '';
      return escapeCsv(val);
    }).join(',')).join('\n');

    return `${headers.map((h) => escapeCsv(h)).join(',')}\n${rowsCsv}`;
  };

  const downloadBlob = (content, filename, type = 'text/csv;charset=utf-8;') => {
    try {
      const blob = new Blob([content], { type });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = filename;
      document.body.appendChild(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(url);
    } catch (err) {
      console.error('Download failed', err);
      alert('Download failed: ' + err.message);
    }
  };

  const handleExportExcel = () => {
    if (!rows || rows.length === 0) {
      alert('No data to export');
      return;
    }
    const csv = convertRowsToCsv(rows, columns);
    // offer as CSV which Excel can open
    const filename = `${(tableTitle || activeSubSection?.label || 'export').replace(/[^a-z0-9\-]/gi, '_')}.csv`;
    downloadBlob(csv, filename, 'text/csv;charset=utf-8;');
  };

  const handleExportPdf = () => {
    if (rows && rows.length > 0) {
      const html = buildHtmlTable(rows, columns, tableTitle || activeSubSection?.label || 'Report');
      const w = openPrintableWindow(html);
      if (w) setTimeout(() => { w.focus(); w.print(); }, 300);
      return;
    }

    const sel = document.querySelector(`.super-admin-section[data-section-id="${activeSubSection?.id}"]`);
    if (sel) {
      const html = `<div>${sel.innerHTML}</div>`;
      const w = openPrintableWindow(html);
      if (w) setTimeout(() => { w.focus(); w.print(); }, 300);
      return;
    }

    alert('No data available to export as PDF');
  };

  // Get filtered quick actions based on mode
  const contextQuickActions = useMemo(() => {
    if (!activeSubSection?.id) return [];
    const actions = getQuickActions(activeSubSection.id, mode);
    const seen = new Set();

    // Deduplicate by id+label
    return actions.filter(({ id, label }) => {
      const key = `${id}-${label}`;
      if (seen.has(key)) return false;
      seen.add(key);
      return true;
    });
  }, [activeSubSection?.id, mode]);

  return (
    <div className="super-admin-topbar">
      {/* HEADER ROW */}
      <div className="super-admin-topbar__header-row">
        <div className="super-admin-topbar__header-left">
          <p className="super-admin-topbar__eyebrow">{activeSection?.schema}</p>
          <h1>{activeSection?.label}</h1>
          <p className="super-admin-topbar__description">
            {activeSection?.description}
          </p>
        </div>

        {/* MODE TOGGLE - Top Right */}
        <div className="super-admin-topbar__header-right">
          <button
            type="button"
            className={`super-admin-topbar__mode-toggle ${isAdvanced ? 'is-advanced' : ''}`}
            onClick={toggleMode}
            title={isAdvanced ? 'Switch to Simple Mode' : 'Switch to Advanced Mode'}
          >
            <span className="super-admin-topbar__mode-icon">
              {isAdvanced ? <BsToggleOn /> : <BsToggleOff />}
            </span>
            <span className="super-admin-topbar__mode-label">
              {isAdvanced ? 'Advanced' : 'Simple'}
            </span>
            <HiOutlineCog6Tooth className="super-admin-topbar__mode-cog" />
          </button>
        </div>
      </div>

      {/* SUB-SECTION TILES */}
      {subSections.length > 0 && (
        <div className="subnav-grid">
          {subSections.map((sub) => {
            const isActive = activeSubSection?.id === sub.id;
            return (
              <button
                key={sub.id}
                type="button"
                onClick={() => handleSubSectionClick(sub.id)}
                className={`subnav-tile ${isActive ? 'is-active' : ''}`}
              >
                <div className="subnav-tile-title">{sub.label}</div>
                {sub.description && (
                  <div className="subnav-tile-desc">{sub.description}</div>
                )}
              </button>
            );
          })}
        </div>
      )}

      {/* CONTROLS ROW */}
      {hasActiveSubSection && (
        <div className="super-admin-topbar__controls">
          {/* Search */}
          <input
            type="search"
            placeholder={`Search ${activeSubSection?.label || 'items'}...`}
            value={query}
            onChange={handleInput}
            className="super-admin-topbar__search"
          />

          {/* Quick Actions */}
          {contextQuickActions.length > 0 && (
            <div className="super-admin-topbar__quick">
              {contextQuickActions.map((a) => (
                <button
                  key={a.id}
                  type="button"
                  className={`super-admin-topbar__chip super-admin-topbar__chip--${a.intent || 'list'}`}
                  onClick={() => {
                    onFilterChange?.('');
                    onQuickActionSelect?.(a.id);
                  }}
                >
                  {a.label}
                </button>
              ))}
            </div>
          )}

          {/* Export Actions */}
          <div className="super-admin-topbar__export-actions">
            <button
              className="super-admin-topbar__icon-btn"
              title="Print"
              type="button"
              onClick={handlePrint}
            >
              <HiOutlinePrinter />
            </button>

            <button
              className="super-admin-topbar__icon-btn"
              title="Export Excel"
              type="button"
              onClick={handleExportExcel}
            >
              <BsFileEarmarkExcel />
            </button>

            <button
              className="super-admin-topbar__icon-btn"
              title="Export PDF"
              type="button"
              onClick={handleExportPdf}
            >
              <PiFilePdfBold />
            </button>
          </div>
        </div>
      )}
    </div>
  );
};

export default TopBar;
