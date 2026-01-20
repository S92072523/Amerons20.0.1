import { useEffect, useState } from 'react';

const API_BASE = import.meta.env.VITE_API_BASE_URL || '';

const chunkArray = (arr, n) => {
  const out = Array.from({ length: n }, () => []);
  arr.forEach((item, idx) => out[idx % n].push(item));
  return out;
};

const titleCase = (s) => {
  if (!s || typeof s !== 'string') return s;
  return s
    .split(' ')
    .map((w) => (w.length === 0 ? w : w.charAt(0).toUpperCase() + w.slice(1).toLowerCase()))
    .join(' ');
};

const groupByTitleOrParent = (categories) => {
  const groups = {};
  categories.forEach((c) => {
    // Prefer explicit Title field if present, otherwise group by ParentCategoryId
    const titleKeyRaw = (c.title || c.Title) ? (c.title || c.Title) : (c.parentCategoryId || c.ParentCategoryId || '__all__');
    const key = titleKeyRaw || '__all__';
    if (!groups[key]) groups[key] = [];
    const nameRaw = c.name || c.Name || '';
    groups[key].push({
      name: titleCase(nameRaw),
      slug: c.slug || c.Slug || null,
      raw: nameRaw,
    });
  });
  return groups;
};

const normalizeIsActive = (c) => {
  if (!c) return false;
  const raw = c.isActive ?? c.IsActive ?? c.active ?? c.Active ?? c.is_active;
  if (raw === undefined || raw === null) return true; // default to visible
  if (typeof raw === 'boolean') return raw;
  if (typeof raw === 'number') return raw !== 0;
  if (typeof raw === 'string') {
    const v = raw.trim().toLowerCase();
    return ['true', '1', 'active', 'enabled', 'yes', 'y'].includes(v);
  }
  return Boolean(raw);
};

export const useNavigationData = (departmentSlug) => {
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [columns, setColumns] = useState([]);

  useEffect(() => {
    let mounted = true;
    const fetchData = async () => {
      setLoading(true);
      setError(null);
      try {
        const [depsRes, catsRes] = await Promise.all([
          fetch(`${API_BASE}/api/departments-catalog`),
          fetch(`${API_BASE}/api/categories`),
        ]);

        if (!depsRes.ok || !catsRes.ok) throw new Error('Failed to fetch navigation data');

        const depsJson = await depsRes.json();
        const catsJson = await catsRes.json();

        const deps = depsJson.rows || depsJson || [];
        const cats = catsJson.rows || catsJson || [];

        const dept = deps.find((d) => String(d.slug || d.Slug || '').toLowerCase() === String(departmentSlug || '').toLowerCase());
        // Only include categories that belong to this department AND are active
        const deptCats = dept
          ? cats.filter((c) =>
              String(c.departmentId || c.DepartmentId) === String(dept.departmentId || dept.DepartmentId) &&
              normalizeIsActive(c)
            )
          : [];

        // Group categories by Title (preferred) or ParentCategoryId
        const grouped = groupByTitleOrParent(deptCats);
        const keys = Object.keys(grouped).filter((k) => grouped[k] && grouped[k].length > 0);

        let cols = [];
        if (keys.length === 0) {
          cols = [];
        } else if (keys.length <= 3) {
          cols = keys.map((k) => ({ title: titleCase(k === '__all__' ? (dept?.name || '') : k), items: grouped[k] }));
        } else {
          // When there are many titled groups, preserve group boundaries
          // Split the list of group keys into up to 3 buckets and keep groups together
          const keyParts = chunkArray(keys, 3);
          cols = keyParts.map((kp, i) => {
            const groups = kp.map((k) => ({ groupTitle: titleCase(k === '__all__' ? (dept?.name || '') : k), items: grouped[k] }));
            // avoid showing a generic header; leave non-first columns without a top title
            return { title: i === 0 ? titleCase(dept?.name || '') : '', items: groups };
          });
        }

        if (mounted) setColumns(cols);
      } catch (err) {
        console.error('useNavigationData error', err);
        if (mounted) setError(err.message || String(err));
      } finally {
        if (mounted) setLoading(false);
      }
    };

    fetchData();
    return () => { mounted = false; };
  }, [departmentSlug]);

  return { loading, error, columns };
};

export default useNavigationData;
