const MetricCard = ({ metric }) => (
  <article className="super-admin-metric">
    <p className="super-admin-metric__pill">{metric.pill}</p>
    <h3>{metric.value}</h3>
    <p className="super-admin-metric__label">{metric.label}</p>
    <p className="super-admin-metric__trend">{metric.trend}</p>
  </article>
);

export default MetricCard;
