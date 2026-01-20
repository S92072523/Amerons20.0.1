// components/AddModal.jsx
// Modal component for creating/editing entities with inline creation support
import { useState, useEffect, useCallback, useMemo, useRef } from 'react';
import { createPortal } from 'react-dom';
import { HiOutlineX, HiOutlinePlus } from 'react-icons/hi';
import { FORM_CONFIGS } from '../config/formConfigs';
import ImageUpload from './ImageUpload';

/**
 * Lookup Field Component with inline create capability
 */
const LookupField = ({
  field,
  value,
  onChange,
  onInlineCreate,
  dependentValue,
  onOptionSelected,
}) => {
  const [options, setOptions] = useState([]);
  const [filteredOptions, setFilteredOptions] = useState([]);
  const [isLoading, setIsLoading] = useState(false);
  const [customMode, setCustomMode] = useState(false);
  const [customValue, setCustomValue] = useState('');
  const [showInlineCreate, setShowInlineCreate] = useState(false); // legacy inline
  const [inlineFormData, setInlineFormData] = useState({});
  const [showCreateModal, setShowCreateModal] = useState(false); // modal-based create for FK

  const normalizeFieldName = (name) => {
    if (!name) return null;
    const candidates = [name, `${name.charAt(0).toUpperCase()}${name.slice(1)}`];
    return candidates;
  };

  const pickFieldValue = (obj, name) => {
    if (!obj || !name) return undefined;
    const candidates = normalizeFieldName(name);
    for (const key of candidates) {
      if (Object.prototype.hasOwnProperty.call(obj, key)) return obj[key];
    }
    return undefined;
  };

  // Compute the actual select value - find matching option value (case-insensitive for GUIDs)
  const selectValue = useMemo(() => {
    if (!value) return '';
    const collection = field.dependsOn ? filteredOptions : options;
    const normalizedValue = String(value).toLowerCase();
    for (const opt of collection) {
      const optValue = pickFieldValue(opt, field.valueField);
      if (optValue !== undefined && String(optValue).toLowerCase() === normalizedValue) {
        return String(optValue); // Return the exact option value to match the <option>
      }
    }
    // If not found in options yet (still loading), return the original value
    // This allows the select to show empty while loading, but won't clear the value
    return isLoading ? value : '';
  }, [value, options, filteredOptions, field.dependsOn, field.valueField, isLoading]);

  // Fetch options from API
  useEffect(() => {
    if (!field.endpoint) return;

    let cancelled = false;
    const fetchOptions = async () => {
      setIsLoading(true);
      try {
        const res = await fetch(`${import.meta.env.VITE_API_BASE_URL}${field.endpoint}`);
        const data = await res.json();
        if (!cancelled) {
          const rows = data.rows || data || [];
          setOptions(rows);
          setFilteredOptions(rows);
          setIsLoading(false);
        }
      } catch (err) {
        console.error(err);
        if (!cancelled) setIsLoading(false);
      }
    };

    fetchOptions();
    return () => { cancelled = true; };
  }, [field.endpoint]);

  // Filter options when dependent value changes
  useEffect(() => {
    if (!field.dependsOn) {
      // If no dependency, show deduped options when appropriate
      if (field.valueField && field.displayField && field.valueField === field.displayField) {
        // dedupe by the value/display field
        const seen = new Set();
        const uniq = [];
        options.forEach((r) => {
          const v = pickFieldValue(r, field.valueField);
          if (v === undefined || v === null) return;
          const key = String(v).toLowerCase();
          if (!seen.has(key)) {
            seen.add(key);
            const obj = {};
            obj[field.valueField] = v;
            uniq.push(obj);
          }
        });
        setFilteredOptions(uniq);
      } else {
        setFilteredOptions(options);
      }
      return;
    }
    if (!dependentValue) {
      setFilteredOptions([]);
      return;
    }
    const targetField = field.filterByField || field.dependsOnTargetField || field.dependsOn;
    const normalized = String(dependentValue).toLowerCase();
    const filtered = options.filter((opt) => {
      const candidate = pickFieldValue(opt, targetField);
      if (candidate === undefined || candidate === null) return false;
      return String(candidate).toLowerCase() === normalized;
    });
    // If the lookup is for titles (valueField === displayField === 'title'), dedupe the filtered rows
    if (field.valueField && field.displayField && field.valueField === field.displayField) {
      const seen = new Set();
      const uniq = [];
      filtered.forEach((r) => {
        const v = pickFieldValue(r, field.valueField);
        if (v === undefined || v === null) return;
        const key = String(v).toLowerCase();
        if (!seen.has(key)) {
          seen.add(key);
          const obj = {};
          obj[field.valueField] = v;
          uniq.push(obj);
        }
      });
      setFilteredOptions(uniq);
    } else {
      setFilteredOptions(filtered);
    }
  }, [options, field.dependsOn, field.filterByField, field.dependsOnTargetField, dependentValue]);

  // If the field allows custom text and the current value isn't present in options,
  // enter custom mode so the value can be edited as free text.
  useEffect(() => {
    if (!field.allowCustom) return;
    if (!value) {
      setCustomMode(false);
      setCustomValue('');
      return;
    }
    const found = (filteredOptions || []).some((opt) => {
      const candidate = pickFieldValue(opt, field.valueField);
      if (candidate === undefined || candidate === null) return false;
      return String(candidate).toLowerCase() === String(value).toLowerCase();
    });
    if (!found) {
      const isTitleField = field.displayField === 'title' || field.name === 'title';
      const currentTitlesCount = (filteredOptions || []).length;
      if (isTitleField && currentTitlesCount >= 3) {
        // Do not allow entering custom mode when department already has 3 titles
        setCustomMode(false);
        setCustomValue('');
      } else {
        setCustomMode(true);
        setCustomValue(value);
      }
    } else {
      setCustomMode(false);
      setCustomValue('');
    }
  }, [field.allowCustom, value, filteredOptions]);

  useEffect(() => {
    if (!field.dependsOn) return;
    // Only clear if options have loaded and the dependent value is missing
    if (!dependentValue && value && options.length > 0) {
      onChange('');
      handleOptionSelect(null);
    }
  }, [field.dependsOn, dependentValue, value, options.length]);

  // NOTE: Removed the effect that clears value when it doesn't exist in options.
  // This was causing lookup fields to lose their selected value when editing,
  // because the check ran before options finished loading (isLoading = true, options = []).
  // The select will simply show a non-matching value as empty selection, which is fine.

  const handleOptionSelect = (selectedValue) => {
    if (!onOptionSelected) return;
    if (!selectedValue) {
      onOptionSelected(field, null);
      return;
    }
    const collection = field.dependsOn ? filteredOptions : options;
    const selected = collection.find((opt) => {
      const candidate = pickFieldValue(opt, field.valueField);
      return candidate !== undefined && String(candidate) === String(selectedValue);
    }) || null;
    onOptionSelected(field, selected);
  };

  const handleInlineSubmit = async (e) => {
    e.preventDefault();
    if (!field.inlineCreateEndpoint) return;

    try {
      const res = await fetch(
        `${import.meta.env.VITE_API_BASE_URL}${field.inlineCreateEndpoint}`,
        {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify(inlineFormData),
        }
      );

      if (res.ok) {
        const created = await res.json();
        // Add to options and select it
        setOptions((prev) => {
          const next = [...prev, created];
          if (!field.dependsOn) {
            setFilteredOptions(next);
          } else {
            // re-apply filter so the new option appears if it matches dependency
            const targetField = field.filterByField || field.dependsOnTargetField || field.dependsOn;
            const candidate = pickFieldValue(created, targetField);
            if (candidate !== undefined && candidate !== null && dependentValue && String(candidate).toLowerCase() === String(dependentValue).toLowerCase()) {
              setFilteredOptions((prevFiltered) => [...prevFiltered, created]);
            }
          }
          return next;
        });
        onChange(created[field.valueField]);
        handleOptionSelect(created[field.valueField]);
        setShowInlineCreate(false);
        setInlineFormData({});
        if (onInlineCreate) onInlineCreate(created);
      }
    } catch (err) {
      console.error('Failed to create inline entity:', err);
    }
  };

  return (
    <div className="add-modal__lookup-field">
      <div className="add-modal__lookup-row">
        {!customMode ? (
          <select
          className="add-modal__select"
          value={selectValue}
          onChange={(e) => {
            const v = e.target.value;
            if (v === '__create_new__') {
              // open modal for creating the referenced entity
              setShowCreateModal(true);
            } else if (field.allowCustom && v === '__custom__') {
              // switch to custom text input mode
              setCustomMode(true);
              setCustomValue('');
              onChange('');
            } else {
              onChange(v);
              handleOptionSelect(v || null);
            }
          }}
          disabled={isLoading || (field.dependsOn && !dependentValue)}
        >
          <option value="">
            {field.dependsOn && !dependentValue
              ? `Select ${field.dependsOnLabel || 'parent'} first`
              : isLoading
              ? 'Loading...'
              : `Select ${field.label}`}
          </option>
          {filteredOptions.map((opt) => {
            const buildDisplayLabel = (o) => {
              if (!o) return '';
              if (field.displayFields && Array.isArray(field.displayFields)) {
                return field.displayFields
                  .map((f) => {
                    const v = pickFieldValue(o, f);
                    return v === undefined || v === null ? '' : String(v).trim();
                  })
                  .filter(Boolean)
                  .join(', ');
              }
              const v = pickFieldValue(o, field.displayField);
              const raw = v === undefined || v === null ? '' : String(v);
              // For title fields, normalize to Title Case for consistent display
              if (field.displayField === 'title' || field.name === 'title') {
                return raw
                  .split(' ')
                  .map((w) => (w.length === 0 ? w : w.charAt(0).toUpperCase() + w.slice(1).toLowerCase()))
                  .join(' ');
              }
              return raw;
            };

            const label = buildDisplayLabel(opt);
            const key = pickFieldValue(opt, field.valueField) || JSON.stringify(opt);
            const value = pickFieldValue(opt, field.valueField);
            return (
              <option key={key} value={value}>
                {label}
              </option>
            );
          })}
          {/* modal-based create option */}
          {field.createEntity && (
            <option value="__create_new__">➕ Create new {field.label}…</option>
          )}
          {field.allowCustom && (() => {
            // Prevent creating more than 3 distinct title groups per department
            const isTitleField = field.displayField === 'title' || field.name === 'title';
            const currentTitlesCount = (filteredOptions || []).length;
            const allowCreateTitle = !isTitleField || currentTitlesCount < 3;
            return allowCreateTitle ? (
              <option value="__custom__">➕ Enter new {field.label}…</option>
            ) : null;
          })()}
        </select>
        ) : (
          <div style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
            <input
              type="text"
              className="add-modal__input"
              value={customValue}
              onChange={(e) => {
                const v = e.target.value;
                setCustomValue(v);
                onChange(v);
              }}
              placeholder={`Enter new ${field.label}`}
              maxLength={field.maxLength}
            />
            <button type="button" className="add-modal__inline-cancel" onClick={() => { setCustomMode(false); setCustomValue(''); onChange(''); }}>
              Choose existing
            </button>
          </div>
        )}

        {field.allowInlineCreate && (() => {
          const isTitleField = field.displayField === 'title' || field.name === 'title';
          const currentTitlesCount = (filteredOptions || []).length;
          const allowInline = !(isTitleField && currentTitlesCount >= 3);
          return allowInline ? (
            <button
              type="button"
              className="add-modal__inline-create-btn"
              onClick={() => setShowInlineCreate(!showInlineCreate)}
              title={`Create new ${field.label}`}
            >
              <HiOutlinePlus />
            </button>
          ) : null;
        })()}
      </div>

      {/* Legacy inline mini-form (kept for backward compat) */}
      {showInlineCreate && field.inlineCreateFields && (
        <div className="add-modal__inline-form">
          <div className="add-modal__inline-form-header">
            <span>Create {field.label}</span>
            <button type="button" onClick={() => setShowInlineCreate(false)}>
              <HiOutlineX />
            </button>
          </div>
          <form onSubmit={handleInlineSubmit}>
            {field.inlineCreateFields.map((inlineField) => (
              <div key={inlineField.name} className="add-modal__inline-field">
                <label>{inlineField.label}</label>
                {inlineField.type === 'select' ? (
                  <select
                    value={inlineFormData[inlineField.name] || ''}
                    onChange={(e) =>
                      setInlineFormData((prev) => ({
                        ...prev,
                        [inlineField.name]: e.target.value,
                      }))
                    }
                    required={inlineField.required}
                  >
                    <option value="">Select...</option>
                    {inlineField.options?.map((opt) => (
                      <option key={opt} value={opt}>
                        {opt}
                      </option>
                    ))}
                  </select>
                ) : (
                  <input
                    type={inlineField.type || 'text'}
                    value={inlineFormData[inlineField.name] || ''}
                    onChange={(e) =>
                      setInlineFormData((prev) => ({
                        ...prev,
                        [inlineField.name]: e.target.value,
                      }))
                    }
                    required={inlineField.required}
                  />
                )}
              </div>
            ))}
            <div className="add-modal__inline-actions">
              <button type="submit" className="add-modal__inline-save">
                Create
              </button>
            </div>
          </form>
        </div>
      )}

      {/* Modal-based create flow for FK parent entities */}
      {showCreateModal && field.createEntity && (
        <AddModal
          isOpen={showCreateModal}
          onClose={() => setShowCreateModal(false)}
          title={FORM_CONFIGS[field.createEntity]?.title || field.label}
          formConfig={FORM_CONFIGS[field.createEntity]}
          entityType={field.createEntity}
          // Prefill dependent field (e.g., departmentId for parent category creation)
          initialData={field.dependsOn && dependentValue ? { [field.dependsOn]: dependentValue } : {}}
          onSubmit={async (newData) => {
            try {
              const endpoint = FORM_CONFIGS[field.createEntity]?.endpoint || field.endpoint;
              const res = await fetch(`${import.meta.env.VITE_API_BASE_URL}${endpoint}`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(newData),
              });
              if (!res.ok) throw new Error(`Failed to create ${field.label} (${res.status})`);
              const created = await res.json();
              // Add created record to all options
              setOptions((prev) => {
                const next = [...prev, created];
                // Also add to filtered options if it matches the dependency filter
                if (field.dependsOn && dependentValue) {
                  const targetField = field.filterByField || field.dependsOnTargetField || field.dependsOn;
                  const createdValue = pickFieldValue(created, targetField);
                  if (createdValue !== undefined && createdValue !== null && 
                      String(createdValue).toLowerCase() === String(dependentValue).toLowerCase()) {
                    setFilteredOptions((prevFiltered) => [...prevFiltered, created]);
                  }
                } else {
                  setFilteredOptions(next);
                }
                return next;
              });
              onChange(created[field.valueField]);
              setShowCreateModal(false);
            } catch (err) {
              console.error('Failed to create via modal:', err);
              // Re-throw so nested AddModal can display error if it surfaces errors (we're not passing submitError props here)
              throw err;
            }
          }}
        />
      )}
    </div>
  );
};

/**
 * Main AddModal Component
 */
const AddModal = ({
  isOpen,
  onClose,
  title,
  formConfig,
  initialData = {},
  onSubmit,
  isEditing = false,
  isSubmitting: externalIsSubmitting = false,
  submitError = null,
  entityType = null,
}) => {
  const [formData, setFormData] = useState(initialData);
  const [internalIsSubmitting, setInternalIsSubmitting] = useState(false);
  const [errors, setErrors] = useState({});
  const [customSelects, setCustomSelects] = useState({});
  const timersRef = useRef({});
  const [liveErrors, setLiveErrors] = useState({});

  const isSubmitting = externalIsSubmitting || internalIsSubmitting;

  // Reset form when modal opens/closes or initial data changes
  // Memoize serialized dependencies so the effect dependency array is stable and lint-friendly
  const initialDataKey = useMemo(() => JSON.stringify(initialData || {}), [initialData]);
  const formSectionsKey = useMemo(() => JSON.stringify(formConfig?.sections || []), [formConfig]);

  useEffect(() => {
    if (isOpen) {
      // Parse memoized values to avoid referencing complex objects directly in the effect
      const sections = JSON.parse(formSectionsKey || '[]');
      const parsedInitial = JSON.parse(initialDataKey || '{}');

      // Initialize with default values from parsed sections
      const defaults = {};
      sections.forEach((section) => {
        section.fields?.forEach((field) => {
          if (field.defaultValue !== undefined) {
            defaults[field.name] = field.defaultValue;
          }
        });
      });

      const newFormData = { ...defaults, ...parsedInitial };
      setFormData((prev) => (JSON.stringify(prev) !== JSON.stringify(newFormData) ? newFormData : prev));
      // initialize custom-select flags for fields that allow custom values
      const customFlags = {};
      sections.forEach((section) => {
        section.fields?.forEach((field) => {
          if (field.allowCustom) {
            const v = newFormData[field.name];
            if (v && field.options && !field.options.includes(v)) {
              customFlags[field.name] = true;
            }
          }
        });
      });
      setCustomSelects(customFlags);
      setErrors({});
    }
    return () => {
      // clear any pending debounce timers when modal unmounts
      Object.values(timersRef.current || {}).forEach((t) => clearTimeout(t));
      timersRef.current = {};
    };
  }, [isOpen, initialDataKey, formSectionsKey]);

  // Update errors when submitError changes
  useEffect(() => {
    if (submitError) {
      setErrors((prev) => ({ ...prev, _form: submitError }));
    }
  }, [submitError]);

  const handleFieldChange = useCallback((fieldName, value) => {
    setFormData((prev) => ({ ...prev, [fieldName]: value }));
    // Clear error for this field
    setErrors((prev) => ({ ...prev, [fieldName]: null }));
  }, []);

  const handleNestedFieldChange = useCallback((path, value) => {
    const parts = path.split('.');
    setFormData((prev) => {
      const newData = { ...prev };
      let current = newData;
      for (let i = 0; i < parts.length - 1; i++) {
        if (!current[parts[i]]) current[parts[i]] = {};
        current[parts[i]] = { ...current[parts[i]] };
        current = current[parts[i]];
      }
      current[parts[parts.length - 1]] = value;
      return newData;
    });
  }, []);

  const pickOptionField = (option, fieldName) => {
    if (!option || !fieldName) return undefined;
    const candidates = [
      fieldName,
      `${fieldName.charAt(0).toUpperCase()}${fieldName.slice(1)}`,
      fieldName.toLowerCase(),
    ];
    for (const key of candidates) {
      if (Object.prototype.hasOwnProperty.call(option, key)) return option[key];
    }
    return undefined;
  };

  const handleLookupSelection = useCallback((fieldConfig, option) => {
    if (!fieldConfig) return;
    if (!fieldConfig.selectTransforms || fieldConfig.selectTransforms.length === 0) {
      if (!option && fieldConfig.clearOnEmpty) {
        setFormData((prev) => {
          if (prev[fieldConfig.name] == null) return prev;
          const next = { ...prev };
          delete next[fieldConfig.name];
          return next;
        });
      }
      return;
    }
    setFormData((prev) => {
      let changed = false;
      const next = { ...prev };
      fieldConfig.selectTransforms.forEach((transform) => {
        if (!transform?.target) return;
        const value = option ? pickOptionField(option, transform.sourceField || transform.target) : undefined;
        if (value === undefined || value === null || option === null) {
          if (Object.prototype.hasOwnProperty.call(next, transform.target)) {
            delete next[transform.target];
            changed = true;
          }
        } else if (next[transform.target] !== value) {
          next[transform.target] = value;
          changed = true;
        }
      });
      return changed ? next : prev;
    });
  }, []);

  const validateForm = useCallback(() => {
    const newErrors = {};
    formConfig?.sections?.forEach((section) => {
      section.fields?.forEach((field) => {
        if (field.required) {
          const value = field.name.includes('.')
            ? field.name.split('.').reduce((obj, key) => obj?.[key], formData)
            : formData[field.name];
          if (!value) {
            newErrors[field.name] = `${field.label} is required`;
          }
        }

        // maxLength validation on submit (defensive)
        const currentValue = field.name.includes('.')
          ? field.name.split('.').reduce((obj, key) => obj?.[key], formData)
          : formData[field.name];
        if (field.maxLength && currentValue && String(currentValue).length > field.maxLength) {
          newErrors[field.name] = `${field.label || field.name} must be at most ${field.maxLength} characters.`;
        }
      });
    });
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  }, [formConfig, formData]);

  // Debounced live duplicate check for common unique fields
  const scheduleLiveCheck = (field, value) => {
    if (!formConfig?.endpoint) return;
    // Prefer explicit uniqueFields provided by form config (derived from DB schema).
    // Fall back to common candidates if not provided.
    const uniqueCandidates = formConfig?.uniqueFields || ['code', 'slug', 'email', 'sku'];
    if (!uniqueCandidates.includes(field.name)) return;

    // clear any existing timer for field
    if (timersRef.current[field.name]) clearTimeout(timersRef.current[field.name]);
    timersRef.current[field.name] = setTimeout(async () => {
      try {
        const base = import.meta.env.VITE_API_BASE_URL || '';
        // Prefer a targeted validator endpoint to avoid fetching entire lists. Fallback to listing endpoint if validator not available.
        const resource =
          formConfig?.validatorResource ||
          entityType ||
          (formConfig.endpoint || '').replace(/^\/+/, '').split('/').filter(Boolean).pop();
        if (resource) {
          try {
            const vres = await fetch(`${base}/api/validators/exists?resource=${resource}&field=${field.name}&value=${encodeURIComponent(value)}`);
            if (vres.ok) {
              const vdata = await vres.json();
              const exists = !!vdata?.exists;
              setLiveErrors((prev) => ({ ...prev, [field.name]: exists ? `${field.label || field.name} '${value}' already exists.` : null }));
              return;
            }
          } catch {
            // validator endpoint unreachable -> fall back to list scan below
          }
        }

        // Fallback: fetch list and scan for duplicates (existing behavior)
        const res = await fetch(`${base}${formConfig.endpoint}`);
        if (!res.ok) {
          setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
          return;
        }
        const data = await res.json();
        const rows = data.rows || data || [];
        const found = rows.some((r) => {
          const candidate = r[field.name] ?? r[field.name.charAt(0).toUpperCase() + field.name.slice(1)];
          if (candidate === undefined || candidate === null) return false;
          return String(candidate).toLowerCase() === String(value).toLowerCase();
        });
        setLiveErrors((prev) => ({ ...prev, [field.name]: found ? `${field.label || field.name} '${value}' already exists.` : null }));
      } catch {
        // network or parse issue - clear live error
        setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
      }
    }, 400);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validateForm()) return;

    setInternalIsSubmitting(true);
    try {
      await onSubmit(formData);
      onClose();
    } catch (err) {
      console.error('Form submission failed:', err);
      // Error will be set via submitError prop or here
      if (!submitError) {
        setErrors({ _form: err.message || 'Submission failed' });
      }
    } finally {
      setInternalIsSubmitting(false);
    }
  };

  const getFieldValue = (fieldName) => {
    if (fieldName.includes('.')) {
      return fieldName.split('.').reduce((obj, key) => obj?.[key], formData);
    }
    return formData[fieldName];
  };

  // Determine whether the form is missing any required fields (used to disable submit)
  let missingRequired = false;
  if (formConfig?.sections) {
    for (const section of formConfig.sections) {
      for (const field of section.fields || []) {
        if (field.required) {
          const v = getFieldValue(field.name);
          if (v === undefined || v === null || v === '') {
            missingRequired = true;
            break;
          }
        }
      }
      if (missingRequired) break;
    }
  }

  const hasLiveError = Object.values(liveErrors || {}).some((v) => !!v);
  const submitDisabled = isSubmitting || internalIsSubmitting || hasLiveError || missingRequired;

  const renderField = (field) => {
    const value = getFieldValue(field.name);
    const onChange = field.name.includes('.')
      ? (val) => handleNestedFieldChange(field.name, val)
      : (val) => handleFieldChange(field.name, val);
    const dependentValue = field.dependsOn ? getFieldValue(field.dependsOn) : undefined;

    switch (field.type) {
      case 'lookup':
        return (
          <LookupField
            field={field}
            value={value}
            onChange={onChange}
            dependentValue={dependentValue}
            onOptionSelected={handleLookupSelection}
          />
        );

      case 'multiLookup':
        return (
          <LookupField
            field={{ ...field, multiple: true }}
            value={value}
            onChange={onChange}
            dependentValue={dependentValue}
            onOptionSelected={handleLookupSelection}
          />
        );

      case 'select': {
        // Support `allowCustom` so users can pick an existing option or
        // choose to create a new value inline.
        const isCustom = !!customSelects[field.name];
        const selectValue = (() => {
          if (!field.allowCustom) return value || '';
          if (isCustom) return '__custom__';
          if (field.options && field.options.includes(value)) return value || '';
          return value ? '__custom__' : '';
        })();

        // When user chooses to create a custom value, replace the select
        // with a single text input (same field name) so no extra fields are
        // added to the form. Provide a small button to go back to existing
        // options.
        if (field.allowCustom && isCustom) {
          return (
            <div>
              <input
                type="text"
                className="add-modal__input"
                value={value || ''}
                onChange={(e) => {
                  const v = e.target.value;
                  onChange(v);
                  if (field.maxLength && v && v.length > field.maxLength) {
                    setLiveErrors((prev) => ({ ...prev, [field.name]: `${field.label || field.name} must be at most ${field.maxLength} characters.` }));
                  } else {
                    setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
                    scheduleLiveCheck(field, v);
                  }
                }}
                maxLength={field.maxLength}
                placeholder={`Enter new ${field.label}`}
              />
              <div style={{ marginTop: 8 }}>
                <button
                  type="button"
                  className="add-modal__inline-cancel"
                  onClick={() => {
                    // revert to select mode and clear custom value
                    setCustomSelects((s) => ({ ...s, [field.name]: false }));
                    onChange('');
                  }}
                >
                  Choose existing
                </button>
              </div>
            </div>
          );
        }

        return (
          <select
            className="add-modal__select"
            value={selectValue}
            onChange={(e) => {
              const v = e.target.value;
              if (field.allowCustom && v === '__custom__') {
                setCustomSelects((s) => ({ ...s, [field.name]: true }));
                onChange('');
              } else {
                setCustomSelects((s) => ({ ...s, [field.name]: false }));
                onChange(v === '' ? '' : v);
              }
            }}
          >
            <option value="">Select {field.label}</option>
            {field.options?.map((opt) => (
              <option key={opt.value || opt} value={opt.value || opt}>
                {opt.label || opt}
              </option>
            ))}
            {field.allowCustom && (
              <option value="__custom__">➕ Create new {field.label}…</option>
            )}
          </select>
        );
      }

      case 'textarea':
        return (
          <textarea
            className="add-modal__textarea"
            value={value || ''}
            onChange={(e) => {
              const v = e.target.value;
              onChange(v);
              if (field.maxLength && v && v.length > field.maxLength) {
                setLiveErrors((prev) => ({ ...prev, [field.name]: `${field.label || field.name} must be at most ${field.maxLength} characters.` }));
              } else {
                setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
              }
            }}
            placeholder={field.placeholder}
            rows={field.rows || 3}
            maxLength={field.maxLength}
          />
        );

      case 'checkbox':
      case 'toggle':
        return (
          <label className="add-modal__toggle">
            <input
              type="checkbox"
              checked={value ?? field.defaultValue ?? false}
              onChange={(e) => onChange(e.target.checked)}
            />
            <span className="add-modal__toggle-slider"></span>
            <span className="add-modal__toggle-text">
              {value ? 'Yes' : 'No'}
            </span>
          </label>
        );

      case 'currency':
      case 'decimal':
        return (
          <input
            type="number"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value ? parseFloat(e.target.value) : '')}
            step="0.01"
            min="0"
            placeholder={field.placeholder || '0.00'}
          />
        );

      case 'number':
        return (
          <input
            type="number"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value ? parseInt(e.target.value, 10) : '')}
            min={field.min}
            max={field.max}
            step={field.step || 1}
          />
        );

      case 'datetime':
        return (
          <input
            type="datetime-local"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value)}
          />
        );

      case 'date':
        return (
          <input
            type="date"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value)}
          />
        );

      case 'time':
        return (
          <input
            type="time"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value)}
          />
        );

      case 'password':
        return (
          <input
            type="password"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value)}
            placeholder={field.placeholder}
          />
        );

      case 'email':
        return (
          <input
            type="email"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => {
              const v = e.target.value;
              onChange(v);
              // maxLength validation (live)
              if (field.maxLength && v && v.length > field.maxLength) {
                setLiveErrors((prev) => ({ ...prev, [field.name]: `${field.label || field.name} must be at most ${field.maxLength} characters.` }));
              } else {
                setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
                scheduleLiveCheck(field, v);
              }
            }}
            maxLength={field.maxLength}
            placeholder={field.placeholder}
          />
        );

      case 'phone':
        return (
          <input
            type="tel"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => onChange(e.target.value)}
            placeholder={field.placeholder || '+1 (555) 123-4567'}
          />
        );

      case 'color':
        return (
          <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
            <input
              type="color"
              style={{
                width: '60px',
                height: '40px',
                border: '1px solid #ccc',
                borderRadius: '4px',
                cursor: 'pointer',
                padding: '2px'
              }}
              value={value || '#000000'}
              onChange={(e) => onChange(e.target.value)}
              title="Pick a color"
            />
            <input
              type="text"
              className="add-modal__input"
              style={{ flex: 1 }}
              value={value || ''}
              onChange={(e) => {
                const v = e.target.value.trim();
                onChange(v);
                // Validate hex format
                if (v && !/^#[0-9A-Fa-f]{3}$|^#[0-9A-Fa-f]{6}$/.test(v)) {
                  setLiveErrors((prev) => ({
                    ...prev,
                    [field.name]: 'Please enter a valid hex color (e.g., #FF5733 or #F53)'
                  }));
                } else if (field.maxLength && v && v.length > field.maxLength) {
                  setLiveErrors((prev) => ({
                    ...prev,
                    [field.name]: `${field.label || field.name} must be at most ${field.maxLength} characters.`
                  }));
                } else {
                  setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
                  scheduleLiveCheck(field, v);
                }
              }}
              maxLength={field.maxLength}
              placeholder={field.placeholder || '#RRGGBB'}
            />
          </div>
        );

      case 'image':
        return (
          <ImageUpload
            value={value || ''}
            onChange={onChange}
            folder={field.folder || null}
            maxSize={field.maxSize || 10}
            accept={field.accept || 'image/*'}
            label={field.uploadLabel || 'Upload Image'}
            placeholder={field.uploadPlaceholder || 'Click to upload or drag and drop'}
            disabled={field.disabled}
            showPreview={field.showPreview !== false}
          />
        );

      case 'text':
      default:
        return (
          <input
            type="text"
            className="add-modal__input"
            value={value || ''}
            onChange={(e) => {
              const v = e.target.value;
              onChange(v);
              // enforce and show maxLength live validation
              if (field.maxLength && v && v.length > field.maxLength) {
                setLiveErrors((prev) => ({ ...prev, [field.name]: `${field.label || field.name} must be at most ${field.maxLength} characters.` }));
              } else {
                setLiveErrors((prev) => ({ ...prev, [field.name]: null }));
                scheduleLiveCheck(field, v);
              }
            }}
            maxLength={field.maxLength}
            placeholder={field.placeholder}
          />
        );
    }
  };

  if (!isOpen) return null;

  // Use portal to render modal at body level for proper centering
  return createPortal(
    <div className="add-modal__overlay" onClick={onClose}>
      <div className="add-modal__container" onClick={(e) => e.stopPropagation()}>
        {/* Header */}
        <div className="add-modal__header">
          <h2 className="add-modal__title">
            {isEditing ? `Edit ${title}` : `Create ${title}`}
          </h2>
          <button
            type="button"
            className="add-modal__close"
            onClick={onClose}
            aria-label="Close modal"
          >
            <HiOutlineX />
          </button>
        </div>

        {/* Scrollable form body */}
        <div className="add-modal__body">
          <form className="add-modal__form" onSubmit={handleSubmit}>
            {errors._form && (
              <div className="add-modal__error-banner">{errors._form}</div>
            )}

            {formConfig?.sections?.map((section, sectionIdx) => (
              <div key={sectionIdx} className="add-modal__section">
                {section.title && (
                  <h3 className="add-modal__section-title">{section.title}</h3>
                )}
                <div className="add-modal__fields">
                  {section.fields?.map((field) => (
                    <div
                      key={field.name}
                      className={`add-modal__field ${
                        field.fullWidth ? 'add-modal__field--full' : ''
                      }`}
                    >
                      <label className="add-modal__label">
                        {field.label}
                        {field.required && (
                          <span className="add-modal__required">*</span>
                        )}
                      </label>
                      {renderField(field)}
                      {(errors[field.name] || liveErrors[field.name]) && (
                        <span className="add-modal__field-error">
                          {errors[field.name] || liveErrors[field.name]}
                        </span>
                      )}
                      {field.hint && (
                        <span className="add-modal__hint">{field.hint}</span>
                      )}
                    </div>
                  ))}
                </div>
              </div>
            ))}

            {/* Actions */}
            <div className="add-modal__actions">
              <button
                type="button"
                className="add-modal__cancel"
                onClick={onClose}
                disabled={isSubmitting}
              >
                Cancel
              </button>
              <button
                type="submit"
                className="add-modal__submit"
                disabled={submitDisabled}
                title={submitDisabled ? (hasLiveError ? Object.values(liveErrors).find(Boolean) : (missingRequired ? 'Please fill required fields' : undefined)) : undefined}
              >
                {isSubmitting
                  ? 'Saving...'
                  : isEditing
                  ? 'Save Changes'
                  : `Create ${title}`}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>,
    document.body
  );
};

export default AddModal;
