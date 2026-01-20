// components/Sidebar.jsx
// Updated Sidebar with mode indicator and filtered sections
import { useAdminMode } from '../context/AdminModeContext';
import { BsLightningCharge, BsShieldCheck } from 'react-icons/bs';

const Sidebar = ({ sections, activeSectionId, onSelectSection, user, onLogout }) => {
  const { isAdvanced } = useAdminMode();

  return (
    <div className={`super-admin-sidebar ${isAdvanced ? 'is-advanced' : 'is-simple'}`}>
      <div className="super-admin-sidebar__brand">
        <div className="super-admin-sidebar__dot" />
        <div>
          <p className="super-admin-sidebar__title">Mission Control</p>
          <p className="super-admin-sidebar__subtitle">
            {isAdvanced ? (
              <>
                <BsLightningCharge style={{ marginRight: 4 }} />
                Advanced Mode
              </>
            ) : (
              <>
                <BsShieldCheck style={{ marginRight: 4 }} />
                Simple Mode
              </>
            )}
          </p>
        </div>
      </div>

      <nav className="super-admin-sidebar__nav">
        {sections.map(({ id, label, icon: SectionIcon, schema }) => {
          const isActive = activeSectionId === id;
          return (
            <button
              key={id}
              type="button"
              className={`super-admin-sidebar__link ${isActive ? 'is-active' : ''}`}
              onClick={() => onSelectSection?.(id)}
            >
              <span className="super-admin-sidebar__link-icon" aria-hidden="true">
                <SectionIcon />
              </span>
              <div>
                <span>{label}</span>
                <small>{schema}</small>
              </div>
            </button>
          );
        })}
      </nav>

      <div className="super-admin-sidebar__footer">
        <div>
          <p>{user?.email ?? 'secure@hidden'}</p>
          <small>Least privilege enforced</small>
        </div>
        <button type="button" className="super-admin-sidebar__logout" onClick={onLogout}>
          Log out
        </button>
      </div>
    </div>
  );
};

export default Sidebar;
