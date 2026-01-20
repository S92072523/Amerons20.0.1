import React from "react";
import "./About.css";

const storyHighlights = [
  {
    title: "BUILDING BRIDGES BETWEEN CONTINENTS",
    copy:
      "We curate the best of Sri Lankan and Asian craftsmanship for retailers, marketplaces, and independent sellers across the United States. From daily essentials to statement home décor, every product in our catalog is selected with the U.S. customer in mind while honoring the story of its maker.",
    image: "/Image/aboutpage_row3_col1.jpg",
  },
  {
    title: "PARTNERSHIPS THAT SCALE",
    copy:
      "Our network of growers, artisans, and factories spans Sri Lanka, India, Vietnam, and beyond. We build flexible programs—private label, wholesale, or mixed-carton—to meet each buyer where they are, helping them start small or scale nationwide without changing how they sell.",
    image: "/Image/aboutpage_row3_col2.jpg",
    reverse: true,
  },
  {
    title: "QUALITY & RESPONSIBILITY",
    copy:
      "Every shipment carries our name, so we audit suppliers, certify materials, and double-inspect packaging before anything leaves port. Long-term relationships, fair pay, and community reinvestment keep our partners strong and our customers confident.",
    image: "/Image/aboutpage_row3_col3.jpg",
  },
  {
    title: "TECH-ENABLED VISIBILITY",
    copy:
      "We replace spreadsheets with shared dashboards, digital documentation, and proactive status alerts. Buyers see the same data as our export desk—real-time inventory, compliance files, and routed ETAs—so there are fewer surprises and faster decisions.",
    image: "/Image/aboutpage_row4_col1.jpg",
    reverse: true,
  },
];

const philanthropyHighlights = [
  {
    title: "SUPPLIER GROWTH LAB",
    copy:
      "We reinvest a portion of every order into workshops that help rural producers modernize equipment, improve safety, and tell their brand story. The result is consistent quality for our buyers and long-term resilience for the communities we source from.",
    image: "/Image/aboutpage_row5_col2.jpg",
    ctaText: "Meet the makers",
    ctaLink: "mailto:partners@ameronsbusiness.com?subject=Supplier%20Growth%20Lab",
  },
  {
    title: "COMMUNITY PACK & SHIP",
    copy:
      "Our packing hub trains young adults in sustainable packaging, digital inventory, and export compliance, creating meaningful jobs while keeping our service levels high.",
    image: "/Image/aboutpage_row5_col3.jpg",
    ctaText: "Tour the facility",
    ctaLink: "mailto:logistics@ameronsbusiness.com?subject=Facility%20Tour",
  },
];

const missionCards = [
  {
    title: "CUSTOM SOURCING SQUADS",
    copy:
      "Brief us on a category and we assemble a vetted micro-team—buyers, merchandisers, and compliance leads—to hunt for the right product mix in days, not months.",
    image: "/Image/aboutpage_row4_col2.jpg",
    ctaText: "Talk to sourcing",
    ctaLink: "mailto:sourcing@ameronsbusiness.com?subject=Custom%20Sourcing",
  },
  {
    title: "QUALITY & COMPLIANCE OPS",
    copy:
      "From FDA filings to sustainability badges, our in-house QA lab and partner inspectors certify every lot so your team doesn’t have to build that infrastructure from scratch.",
    image: "/Image/aboutpage_row6_col1.jpg",
    ctaText: "Review standards",
    ctaLink: "mailto:qa@ameronsbusiness.com?subject=Quality%20Playbook",
  },
  {
    title: "LOGISTICS VISIBILITY",
    copy:
      "We coordinate drayage, consolidation, and final-mile handoffs with milestone alerts and live tracking dashboards that slot into your existing workflow.",
    image: "/Image/aboutpage_row6_col2.jpg",
    ctaText: "See a demo",
    ctaLink: "mailto:hello@ameronsbusiness.com?subject=Logistics%20Demo",
  },
  {
    title: "GROWTH PARTNER PROGRAM",
    copy:
      "Merchandising calendars, POP ideas, and replenishment curves—we share the data we gather across channels so you can plan promotions with confidence.",
    image: "/Image/aboutpage_row6_col3.jpg",
    ctaText: "Join the program",
    ctaLink: "mailto:growth@ameronsbusiness.com?subject=Growth%20Program",
  },
];

const quoteBlocks = [
  {
    quote:
      "“ Amerons Business didn’t just place an order—they coached us on export standards and paid fair deposits so we could hire more artisans. ”",
    author: "SAPPHIRE HANDLOOMS TEAM",
    role: "PARTNER WORKSHOP – SRI LANKA",
    link: "mailto:partners@ameronsbusiness.com?subject=Hear%20from%20Suppliers",
    linkText: "Hear their story",
    image: "/Image/aboutpage_row2_col1.jpg",
  },
  {
    quote:
      "“ We exist to make cross-border trade feel personal—technology for clarity, humans for trust, and a promise that every shipment reflects our shared reputation. ”",
    author: "AMERONS BUSINESS LEADERSHIP",
    role: "GLOBAL PARTNER SERVICES",
    link: "mailto:hello@ameronsbusiness.com?subject=Founder%20Conversation",
    linkText: "Chat with us",
    image: "/Image/aboutpage_row2_col2.jpg",
  },
];

const AmeronsAbout = () => {
  return (
    <main className="about-page">
      <section
        className="about-hero about-hero--bg"
      >
        <div className="about-hero__overlay" />
        <div className="about-hero__content">
          <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
          <h1>Exporting quality from Sri Lanka to the USA.</h1>
          <p>
            We bridge manufacturers across South Asia with U.S. retailers,
            marketplaces, and entrepreneurs—combining on-the-ground sourcing,
            technology, and logistics support so cross-border trade feels easy.
          </p>
        </div>
      </section>

      <section className="about-intro">
        <div className="about-intro__inner">
          <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
          <p>
            Amerons Business was born from a simple observation: Sri Lankan and
            Asian producers create remarkable goods, yet accessing U.S. shelves
            was complicated. Today we stand in the middle—representing makers,
            translating market requirements, and giving American buyers a single
            partner for sourcing, compliance, and delivery.
          </p>
        </div>
      </section>

      {storyHighlights.map((section) => (
        <section
          key={section.title}
          className={`about-story ${section.reverse ? "about-story--reverse" : ""}`}
        >
          <div className="about-story__image">
            <img src={section.image} alt={section.title} />
          </div>
          <div className="about-story__content">
            <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
            <h2>{section.title}</h2>
            <p>{section.copy}</p>
          </div>
        </section>
      ))}

      <section
        className="about-quote about-quote--bg-1"
      >
        <div className="about-quote__overlay" />
        <div className="about-quote__inner">
          <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
          <blockquote>{quoteBlocks[0].quote}</blockquote>
          <cite>
            <strong>{quoteBlocks[0].author}</strong>
            <span>{quoteBlocks[0].role}</span>
          </cite>
          <a
            href={quoteBlocks[0].link}
            target="_blank"
            rel="noreferrer"
            className="about-link"
          >
            {quoteBlocks[0].linkText}
          </a>
        </div>
      </section>

      <section className="about-philanthropy">
        {philanthropyHighlights.map((item) => (
          <article key={item.title} className="about-philanthropy__item">
            <div className="about-philanthropy__image">
              <img src={item.image} alt={item.title} />
            </div>
            <div className="about-philanthropy__content">
              <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
              <h3>{item.title}</h3>
              <p>{item.copy}</p>
              <a href={item.ctaLink} target="_blank" rel="noreferrer" className="about-link">
                {item.ctaText}
              </a>
            </div>
          </article>
        ))}
      </section>

      <section
        className="about-quote about-quote--bg-2"
      >
        <div className="about-quote__overlay" />
        <div className="about-quote__inner">
          <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
          <blockquote>{quoteBlocks[1].quote}</blockquote>
          <cite>
            <strong>{quoteBlocks[1].author}</strong>
            <span>{quoteBlocks[1].role}</span>
          </cite>
          <a
            href={quoteBlocks[1].link}
            target="_blank"
            rel="noreferrer"
            className="about-link"
          >
            {quoteBlocks[1].linkText}
          </a>
        </div>
      </section>

      <section className="about-mission">
        <div className="about-mission__grid">
          {missionCards.map((card) => (
            <article key={card.title} className="about-mission__card">
              <div className="about-mission__media">
                <img src={card.image} alt={card.title} />
              </div>
              <div className="about-mission__body">
                <span className="about-eyebrow">ABOUT AMERONS BUSINESS</span>
                <h4>{card.title}</h4>
                <p>{card.copy}</p>
                <a href={card.ctaLink} target="_blank" rel="noreferrer" className="about-link">
                  {card.ctaText}
                </a>
              </div>
            </article>
          ))}
        </div>
      </section>

      <section
        className="about-commitment about-commitment--bg"
      >
        <div className="about-commitment__overlay" />
        <div className="about-commitment__content">
          <span className="about-eyebrow">BUILDING OUR COMMITMENT</span>
          <h2>
            Our flagship consolidation center keeps production, packaging, and
            documentation under one roof—so buyers get dependable lead times and
            transparent communication.
          </h2>
          <p>
            We continue to invest in technology, people, and shared success as we
            expand deeper into the United States, partnering with retailers who
            want a long-term export ally.
          </p>
          <a
            href="mailto:hello@ameronsbusiness.com?subject=Partnership%20Inquiry"
            target="_blank"
            rel="noreferrer"
            className="about-link about-link--light"
          >
            Start a conversation
          </a>
        </div>
      </section>
    </main>
  );
};

export default AmeronsAbout;
