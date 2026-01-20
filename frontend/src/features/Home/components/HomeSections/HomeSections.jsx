import React, { useEffect, useState } from "react";
import "bootstrap/dist/css/bootstrap.min.css";
import "./HomeSections.css";
import homeData from "../../data/homeData.json";

const { heroContent, discoveryCategories, collectionSpotlights, inspirationGrid, highlightStories } = homeData;

const HomeSections = () => {
  const [activeSlide, setActiveSlide] = useState(0);

  useEffect(() => {
    const nextSlide = () =>
      setActiveSlide((prev) => (prev + 1) % collectionSpotlights.length);

    const intervalId = window.setInterval(nextSlide, 7000);
    return () => window.clearInterval(intervalId);
  }, []);

  const handleSlideChange = (direction) => {
    setActiveSlide((prev) => {
      if (direction === "next") {
        return (prev + 1) % collectionSpotlights.length;
      }
      return (prev - 1 + collectionSpotlights.length) % collectionSpotlights.length;
    });
  };

  

  return (
    <div className="home-shell">
      <section className="hero-section" aria-label="Velasca hero">
        <picture>
          <source media="(max-width: 767px)" srcSet={heroContent.mobileImage} />
          <img src={heroContent.desktopImage} alt="Italian gentleman in tailored Velasca look" />
        </picture>
        <div className="hero-cta">
          <a className="primary-button" href={heroContent.ctaLink} target="_blank" rel="noreferrer">
            {heroContent.ctaText}
          </a>
        </div>
      </section>

      <section className="discovery" aria-label="Shop by category">
        <div className="section-inner">
          <div className="discovery-grid">
            {discoveryCategories.map((category) => (
              <a
                key={category.title}
                className="discovery-card"
                href={category.link}
                target="_blank"
                rel="noreferrer"
                aria-label={`Explore ${category.title.toLowerCase()}`}
              >
                <div className="discovery-image">
                  <img src={category.image} alt={category.title} />
                </div>
                <div className="discovery-caption">
                  <p className="eyebrow">{category.description}</p>
                  <div className="card-title-row">
                    <h3>{category.title}</h3>
                    <svg width="24" height="24" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                      <path
                        d="M15.67 9.34 18.29 12l-2.62 2.66M18.29 12H5.71"
                        stroke="currentColor"
                        strokeWidth="1.5"
                        strokeLinecap="round"
                        strokeLinejoin="round"
                      />
                    </svg>
                  </div>
                </div>
              </a>
            ))}
          </div>
        </div>
      </section>

      <section className="collection-slider" aria-label="Collection focus">
        <div className="section-inner">
          <div className="collection-slider__frame">
            <button
              className="slider-nav slider-nav--prev"
              type="button"
              onClick={() => handleSlideChange("prev")}
              aria-label="Previous highlight"
            >
              <svg width="26" height="26" viewBox="0 0 24 24" aria-hidden="true">
                <path
                  d="m14.5 6-5 6 5 6"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.5"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                />
              </svg>
            </button>
            <div className="collection-slider__viewport" aria-live="polite">
              <div
                className="collection-track"
                style={{ transform: `translateX(-${activeSlide * 100}%)` }}
              >
                {collectionSpotlights.map((spotlight, index) => (
                  <a
                    key={spotlight.title}
                    className={`collection-card ${index === activeSlide ? "is-active" : ""}`}
                    href={spotlight.link}
                    target="_blank"
                    rel="noreferrer"
                    style={{ backgroundImage: `url(${spotlight.image})` }}
                    aria-hidden={index !== activeSlide}
                    tabIndex={index === activeSlide ? 0 : -1}
                  >
                    <span className="sr-only">{spotlight.title}</span>
                    <div className="collection-card__content">
                      <span className="collection-card__pill">{spotlight.title}</span>
                    </div>
                  </a>
                ))}
              </div>
            </div>
            <button
              className="slider-nav slider-nav--next"
              type="button"
              onClick={() => handleSlideChange("next")}
              aria-label="Next highlight"
            >
              <svg width="26" height="26" viewBox="0 0 24 24" aria-hidden="true">
                <path
                  d="m9.5 18 5-6-5-6"
                  fill="none"
                  stroke="currentColor"
                  strokeWidth="1.5"
                  strokeLinecap="round"
                  strokeLinejoin="round"
                />
              </svg>
            </button>
            <div className="slider-dots" role="tablist">
              {collectionSpotlights.map((spotlight, index) => (
                <button
                  key={spotlight.title}
                  type="button"
                  className={`slider-dot ${index === activeSlide ? "is-active" : ""}`}
                  onClick={() => setActiveSlide(index)}
                  aria-label={`Go to slide ${index + 1}: ${spotlight.title}`}
                  aria-selected={index === activeSlide}
                  role="tab"
                />
              ))}
            </div>
          </div>
        </div>
      </section>

      <section className="inspiration" aria-labelledby="inspiration-title">
        <div className="section-inner">
          <div className="section-heading centered">
            <h2 id="inspiration-title" className="serif">
              Get inspired
            </h2>
          </div>
          <div className="inspiration-grid">
            {inspirationGrid.map((item) => (
              <a
                key={item.title}
                className="inspiration-card"
                href={item.link}
                target="_blank"
                rel="noreferrer"
              >
                <img src={item.image} alt={item.title} />
                <div className="inspiration-card__caption">
                  <h3>{item.title.toUpperCase()}</h3>
                  <svg width="24" height="24" viewBox="0 0 24 24" fill="none" aria-hidden="true">
                    <path
                      d="M15.67 9.34 18.29 12l-2.62 2.66M18.29 12H5.71"
                      stroke="currentColor"
                      strokeWidth="1.5"
                      strokeLinecap="round"
                      strokeLinejoin="round"
                    />
                  </svg>
                </div>
              </a>
            ))}
          </div>
        </div>
      </section>

      <section className="highlight-stories" aria-label="Velasca world">
        <div className="section-inner">
          {highlightStories.map((story) => (
            <a
              key={story.title}
              className={`highlight-card ${story.reverse ? "highlight-card--reverse" : ""}`}
              href={story.link}
              target="_blank"
              rel={story.external ? "noreferrer noopener" : "noreferrer"}
            >
              <div className="highlight-card__image">
                <img src={story.image} alt={story.title} />
              </div>
              <div className="highlight-card__body">
                <p className="eyebrow">{story.eyebrow}</p>
                <h2 className="serif">{story.title}</h2>
              </div>
            </a>
          ))}
        </div>
      </section>

      {/* Instagram feed and newsletter sections removed per user request */}
    </div>
  );
};

export default HomeSections;
