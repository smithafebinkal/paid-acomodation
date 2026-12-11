import type { Metadata } from "next";
import "./globals.css";

export const metadata: Metadata = {
  title: "Starling Home | Co-living & PG in Kunnumpuram, Kakkanad",
  description:
    "Quiet co-living in Kunnumpuram, Kakkanad. Sunlit private and twin-sharing PG rooms, transparent monthly rent and easy access to Infopark."
};

export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
