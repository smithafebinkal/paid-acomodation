"use client";

import { useMemo, useState, type ReactNode } from "react";
import {
  ArrowDownRight, ArrowRight, ArrowUpRight, BedDouble, Check, CheckCircle2,
  ChevronDown, Clock3, Coffee, Home, KeyRound, MapPin, Menu, MessageCircle,
  ParkingCircle, Send, ShieldCheck, Sparkles, Tv, WashingMachine, Wifi, X
} from "lucide-react";

type Room = {
  id: string;
  name: string;
  subtitle: string;
  price: number;
  open: string;
  description: string;
  image: string;
  features: string[];
};

const rooms: Room[] = [
  {
    id: "twin",
    name: "Twin Sharing",
    subtitle: "2 beds · Dual study desks",
    price: 7500,
    open: "3 beds open",
    description: "A comfortable shared room with under-bed storage, two dedicated desks and cross-ventilated garden windows.",
    image: "/images/twin-sharing.png",
    features: ["Two single beds", "Study desks", "Garden-facing windows"]
  },
  {
    id: "single",
    name: "Single Study",
    subtitle: "Private room · Ergonomic desk",
    price: 11500,
    open: "2 rooms open",
    description: "A private, sunlit room with wooden flooring, a full-height wardrobe, ergonomic chair and balcony access.",
    image: "/images/single-study.png",
    features: ["Private room", "Ergonomic desk", "Wardrobe"]
  },
  {
    id: "deluxe",
    name: "Deluxe Single",
    subtitle: "Double bed · TV & attached bath",
    price: 13500,
    open: "1 room open",
    description: "An en-suite private room featuring a double bed, built-in overhead cabinetry and wall-mounted smart TV.",
    image: "/images/deluxe-single.png",
    features: ["Attached bathroom", "Double bed", "Smart TV"]
  }
];

const budgetOptions = [
  { label: "₹6,500 – ₹8,500", value: "6500-8500" },
  { label: "₹8,500 – ₹12,000", value: "8500-12000" },
  { label: "₹12,000 – ₹15,000", value: "12000-15000" }
];

export default function HomeExperience() {
  const [selectedRoom, setSelectedRoom] = useState("single");
  const [budget, setBudget] = useState("8500-12000");
  const [name, setName] = useState("");
  const [phone, setPhone] = useState("");
  const [email, setEmail] = useState("");
  const [naturalText, setNaturalText] = useState("");
  const [notice, setNotice] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const [parsed, setParsed] = useState(false);

  const room = useMemo(() => rooms.find((item) => item.id === selectedRoom) ?? rooms[1], [selectedRoom]);
  const budgetLabel = budgetOptions.find((item) => item.value === budget)?.label ?? budgetOptions[1].label;

  const selectRoom = (id: string) => {
    setSelectedRoom(id);
    const selected = rooms.find((item) => item.id === id);
    if (selected) {
      setBudget(selected.price < 9000 ? "6500-8500" : selected.price < 12500 ? "8500-12000" : "12000-15000");
     
      document.getElementById("enquiry")?.scrollIntoView({ behavior: "smooth", block: "start" });
    }
  };

  const parseRequirements = () => {
    const value = naturalText.toLowerCase();
    const foundRoom = value.includes("twin") || value.includes("sharing")
      ? "twin"
      : value.includes("deluxe") || value.includes("attached bath")
        ? "deluxe"
        : "single";
    setSelectedRoom(foundRoom);
    const amount = value.match(/(?:under|below|budget(?: of)?|₹)\s*([0-9,]+)/);
    if (amount) {
      const n = Number(amount[1].replaceAll(",", ""));
      setBudget(n <= 8500 ? "6500-8500" : n <= 12000 ? "8500-12000" : "12000-15000");
    }
    setParsed(true);
  };

  async function submitEnquiry() {
    const guestName = name.trim();
    const guestPhone = phone.trim();
    const guestEmail = email.trim();
    if (!guestName || !guestPhone || !guestEmail) {
      setNotice("Please enter your name, phone number and email address.");
      return;
    }
    setSubmitting(true);
    setNotice("");
    const payload = {
      guestName:guestName,
      phone: guestPhone,
      email: guestEmail,
      roomType: room.name,
      budgetRange: budgetLabel,
      requirements: naturalText.trim() || `Interested in ${room.name}; monthly budget ${budgetLabel}.`,
      source: "PublicWebsite"
    };
    const apiBase = process.env.NEXT_PUBLIC_API_BASE_URL?.replace(/\/$/, "");
    try {
      if (apiBase) {
        const response = await fetch(`${apiBase}/api/enquiries`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(payload)
        });
        if (!response.ok && response.status !== 201) throw new Error("The enquiry could not be submitted. Please try again.");
        setNotice(`Thank you, ${guestName}. Your room enquiry has been received. Our team will contact you shortly.`);
      } else {
        setNotice(`Demo mode: your ${room.name} enquiry is ready. Configure NEXT_PUBLIC_API_BASE_URL to save it through your ASP.NET Core API.`);
      }
    } catch (error) {
      setNotice(error instanceof Error ? error.message : "Something went wrong. Please try again.");
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <main>
      <header className="site-header">
        <a className="brand" href="#home" aria-label="Starling Home">
          <span className="brand-mark"><Home size={20} strokeWidth={2.2} /></span>
          <span><strong>Starling Home</strong><small>KUNNUMPURAM · KAKKANAD</small></span>
        </a>
        <nav className={mobileMenuOpen ? "main-nav open" : "main-nav"}>
          <a href="#surroundings" onClick={() => setMobileMenuOpen(false)}>Surroundings</a>
          <a href="#rooms" onClick={() => setMobileMenuOpen(false)}>Rooms & Rent</a>
          <a href="#enquiry" className="nav-cta" onClick={() => setMobileMenuOpen(false)}>Enquire now <ArrowUpRight size={15}/></a>
        </nav>
        <button className="mobile-menu" aria-label="Toggle navigation" onClick={() => setMobileMenuOpen(!mobileMenuOpen)}>
          {mobileMenuOpen ? <X /> : <Menu />}
        </button>
      </header>

      <section className="hero section-wrap" id="home">
        <div className="hero-copy">
          <div className="eyebrow"><MapPin size={14}/> 8 MIN FROM INFOPARK, KAKKANAD</div>
          <h1>Quiet co-living<br/><em>in Kunnumpuram.</em></h1>
          <p className="hero-lead">Sunlit private and twin-sharing PG rooms tucked into a green residential lane in Kakkanad. Transparent monthly rent, zero brokerage, and fast fiber Wi-Fi.</p>
          <div className="hero-actions">
            <a className="button button-dark" href="#enquiry">Send room enquiry <ArrowUpRight size={17}/></a>
            <a className="text-link" href="#rooms">Compare rooms <ArrowDownRight size={17}/></a>
          </div>
          <div className="hero-stats">
            <div><strong>₹7,500<span>+</span></strong><small>MONTHLY RENT</small></div>
            <div><strong>2.4 <span>km</span></strong><small>TO INFOPARK GATE</small></div>
            <div><strong>150 <span>Mbps</span></strong><small>DEDICATED FIBER</small></div>
          </div>
        </div>
        <div className="hero-visual">
          <div className="hero-image">
            <img src="/images/main-home.jpg" alt="Starling Home exterior surrounded by greenery" />
          </div>
          <div className="image-note"><span className="note-dot"/> A calmer corner of Kakkanad <span>↗</span></div>
          <div className="floating-card"><span className="floating-icon"><KeyRound size={18}/></span><div><strong>Move in with ease</strong><small>Zero brokerage · Flexible visits</small></div></div>
        </div>
      </section>

      <section className="location-band">
        <div className="section-wrap location-inner">
          <div className="location-title"><span className="mini-icon"><MapPin size={18}/></span><div><small>THE NEIGHBOURHOOD</small><strong>Kunnumpuram · Kakkanad</strong></div></div>
          <p>Set back from the main Kakkanad road, close to tech parks, everyday essentials and neighbourhood eateries.</p>
          <a href="#surroundings">Explore the area <ArrowUpRight size={15}/></a>
        </div>
      </section>

      <section className="section-wrap surroundings section-space" id="surroundings">
        <div className="section-heading">
          <div><div className="eyebrow">A PLACE TO SETTLE IN</div><h2>Facility & Kunnumpuram<br/><em>surroundings.</em></h2></div>
          <p>Set back from the main Kakkanad arterial road on a shaded residential plot, with easy access to tech parks, Kusumagiri bus stop, and neighbourhood eateries.</p>
        </div>
        <div className="surround-grid">
          <div className="surround-photo">
            <img src="/images/house-surrounding.jpg" alt="Starling Home courtyard and green surroundings"/>
            <div className="photo-caption"><span>01 / THE PROPERTY</span><strong>Room to breathe, space to belong.</strong></div>
          </div>
          <div className="surround-content">
            <div className="address-card"><MapPin size={18}/><div><small>FIND US</small><strong>Kunnumpuram · Pin 682030</strong><span>Lane 4, Kakkanad, Kochi</span></div></div>
            <h3>Included at Starling Home</h3>
            <p>Every monthly plan covers utilities and shared residential facilities—no hidden maintenance surcharges.</p>
            <div className="amenities-grid">
              <Amenity icon={<Wifi/>} title="150 Mbps Fiber Wi-Fi"/>
              <Amenity icon={<WashingMachine/>} title="Washing machine"/>
              <Amenity icon={<ShieldCheck/>} title="Inverter backup"/>
              <Amenity icon={<ParkingCircle/>} title="Two-wheeler parking"/>
              <Amenity icon={<Coffee/>} title="Shared pantry & RO"/>
              <Amenity icon={<CheckCircle2/>} title="Bi-weekly housekeeping"/>
            </div>
            <div className="nearby-list">
              <div><span>Kusumagiri Junction</span><strong>4 min walk</strong></div>
              <div><span>Kakkanad Civil Station</span><strong>6 min drive</strong></div>
            </div>
          </div>
        </div>
      </section>

      <section className="rooms-section section-space" id="rooms">
        <div className="section-wrap">
          <div className="section-heading rooms-heading">
            <div><div className="eyebrow">SIMPLE, TRANSPARENT PRICING</div><h2>Rooms & transparent<br/><em>monthly rent.</em></h2></div>
            <p>Pick a room tier below to pre-fill your enquiry, or describe what you need in plain words further down.</p>
          </div>
          <div className="deposit-note"><Check size={15}/> 1-month refundable deposit <span>·</span> Utilities included in monthly rent</div>
          <div className="room-grid">
            {rooms.map((item, index) => (
              <article className="room-card" key={item.id}>
                <div className="room-image">
                  <img src={item.image} alt={`${item.name} accommodation room`} />
                  <span className="room-number">0{index + 1}</span>
                </div>
                <div className="room-card-body">
                  <div className="room-topline"><span>{item.subtitle}</span><span className="availability-dot">{item.open}</span></div>
                  <h3>{item.name}</h3>
                  <p>{item.description}</p>
                  <div className="room-card-bottom"><div className="price">₹{item.price.toLocaleString("en-IN")}<small>/mo</small></div><button onClick={() => selectRoom(item.id)} className="select-room">Select room <ArrowUpRight size={15}/></button></div>
                </div>
              </article>
            ))}
          </div>
        </div>
      </section>

      <section className="section-wrap enquiry-section section-space" id="enquiry">
        <div className="enquiry-intro">
          <div className="eyebrow">LET'S FIND YOUR ROOM</div>
          <h2>Enquire<br/><em>your way.</em></h2>
          <p>Pick your room type and monthly budget using the classic form, or type what you are looking for in natural language—both stay in sync.</p>
          <div className="summary-card">
            <div className="summary-heading"><Sparkles size={16}/> LIVE ENQUIRY SUMMARY</div>
            <div><span>Room</span><strong>{room.name}</strong></div>
            <div><span>Budget</span><strong>{budgetLabel}</strong></div>
            <div className="summary-footer"><Clock3 size={15}/> Visits welcome daily 10 AM – 6 PM</div>
          </div>
          <div className="visit-note"><MapPin size={16}/> Kunnumpuram Lane 4, Kakkanad</div>
        </div>

        <div className="enquiry-panel">
          <div className="combined-form-header">
            <div className="combined-form-icon"><BedDouble size={18}/></div>
            <div>
              <strong>Room enquiry</strong>
              <span>Choose your room and tell us a little about your stay.</span>
            </div>
          </div>
          <div className="form-content combined-form">
            <label>Room type</label>
            <div className="choice-grid">
              {rooms.map((item) => <button type="button" key={item.id} className={selectedRoom === item.id ? "choice selected" : "choice"} onClick={() => setSelectedRoom(item.id)}><span>{item.name}</span><small>₹{item.price.toLocaleString("en-IN")}</small></button>)}
            </div>

            <label>Monthly cost range</label>
            <div className="budget-grid">
              {budgetOptions.map((item) => <button type="button" key={item.value} className={budget === item.value ? "budget-choice selected" : "budget-choice"} onClick={() => setBudget(item.value)}>{item.label}</button>)}
            </div>

            <div className="natural-request-block">
              <label htmlFor="natural-request">Describe your ideal stay in plain words <span className="optional-label">OPTIONAL</span></label>
              <textarea id="natural-request" rows={3} value={naturalText} onChange={(e) => {setNaturalText(e.target.value); setParsed(false);}} placeholder="E.g. Looking for a single room with a study desk under ₹12,000 from July."/>
              <div className="natural-tools">
                <div className="try-row"><span>TRY:</span><button type="button" onClick={() => {setNaturalText("Twin sharing room around ₹7,500 near Infopark."); setParsed(false);}}>Twin sharing ~₹7,500</button><button type="button" onClick={() => {setNaturalText("Deluxe single room under ₹14,000 with attached bathroom."); setParsed(false);}}>Deluxe single under ₹14,000</button></div>
                <button type="button" className="parse-button" onClick={parseRequirements}><Sparkles size={15}/> Parse my requirements</button>
              </div>
              {parsed && <div className="detected-box"><div><CheckCircle2 size={16}/> DETECTED REQUIREMENTS</div><strong>{room.name}</strong><span>{budgetLabel}</span><small>Demo parser. Connect your ASP.NET Core AI endpoint for live requirement extraction.</small></div>}
            </div>

            <div className="field-grid contact-fields">
              <div className="field"><label htmlFor="guest-name">Your name</label><input id="guest-name" value={name} onChange={(e) => setName(e.target.value)} placeholder="e.g. Ananya Menon" autoComplete="name"/></div>
              <div className="field"><label htmlFor="guest-phone">Phone or WhatsApp</label><input id="guest-phone" value={phone} onChange={(e) => setPhone(e.target.value)} placeholder="+91 98765 43210" inputMode="tel" autoComplete="tel"/></div>
              <div className="field"><label htmlFor="guest-email">Email ID</label><input id="guest-email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} placeholder="you@example.com" autoComplete="email"/></div>
            </div>
            <div className="callback-note"><CheckCircle2 size={16}/> Instant callback within 2 hours</div>
            <button className="button button-dark submit-button" disabled={submitting} onClick={submitEnquiry}>{submitting ? "Sending..." : "Send room enquiry"} <ArrowUpRight size={17}/></button>
          </div>
          {notice && <div className="notice" role="status">{notice}</div>}
        </div>
      </section>

      <footer className="site-footer">
        <div className="footer-brand"><span className="brand-mark"><Home size={18}/></span><div><strong>Starling Home</strong><small>CO-LIVING, WITH ROOM TO BREATHE.</small></div></div>
        <div className="footer-address"><strong>Come say hello.</strong><span>Lane 4, Kunnumpuram, Kakkanad, Kochi 682030</span><a href="tel:+919847042110">+91 98470 42110</a><a href="mailto:hello@starlinghome.in">hello@starlinghome.in</a></div>
        <div className="footer-bottom"><span>© 2025 Starling Home</span><span>Thoughtful stays in Kakkanad, Kochi.</span><a href="#home">Back to top ↑</a></div>
      </footer>
    </main>
  );
}

function Amenity({ icon, title }: { icon: ReactNode; title: string }) {
  return <div className="amenity"><span>{icon}</span><strong>{title}</strong></div>;
}
