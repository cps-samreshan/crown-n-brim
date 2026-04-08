System Specification & Design Blueprint: Crown & Brim
Author: Samreshan Sahani (ID: NP069749)
Platform: Mobile-First E-Commerce Web Application
Core Stack: ASP.NET Core MVC, PostgreSQL, Tailwind CSS, Google OAuth

1. Brand Identity & UI/UX Vibe (The Aesthetic)
Crown & Brim rejects the cluttered look of standard e-commerce. The design language is "Quiet Luxury" mixed with High-End Editorial. It should feel less like a store and more like an interactive digital lookbook.

Color Palette:

Backgrounds: A dynamic wavy split-screen using Deep Charcoal (#121212) and Warm Cream (#F7F5F0).

Primary Text: Charcoal on light backgrounds, Cream on dark backgrounds.

Accent Color: Electric Cyan (#00FFFF) or Bold Crimson (#DC143C) for primary CTAs (Call to Actions) to provide a sharp, modern streetwear contrast against the formal base colors.

Typography:

Headings (Display): Playfair Display (or a similar elegant Serif). Used for hat names and massive hero text.

Body & UI (Functional): Inter or Helvetica Neue (Clean Sans-Serif). Used for prices, descriptions, and buttons to maintain strict legibility.

Visual Elements:

High-resolution product images with transparent backgrounds, styled to look like they are floating in 3D space over the wavy split-screen.

Frosted glass (blur) effects for sticky navigation bars.

Rounded-square, high-contrast parameter buttons (for selecting sizing and styles).

2. System Architecture
The system uses the Model-View-Controller (MVC) design pattern, separating backend data logic from the frontend UI.

Framework: ASP.NET Core MVC.

Database: PostgreSQL, accessed via Entity Framework Core (Npgsql).

Views: Razor views (.cshtml) styled entirely with utility classes from Tailwind CSS.

Authentication: Google OAuth 2.0 (Single Sign-On) integrated via ASP.NET Core Identity.

Payment Integration: Dummy/Mock API simulating a Stripe Checkout flow.

3. User Roles & Core Features
A. Customer (Shopper) Features

Authentication:

One-tap login via Google OAuth.

Standard email/password registration fallback.

Product Discovery:

Browse by Category (Snapbacks, Fedoras, Beanies, Panamas).

Advanced Filtering: Sort by Material (e.g., Wool, Cotton), Brim Style, and Price.

Real-time search bar.

Shopping Experience:

Add items to the cart with specific size and quantity variables.

Wishlist mechanism (saving items to a user profile).

Checkout Flow:

Cart summary with dynamically calculated totals.

Dummy payment submission (capturing mock credit card details and returning a simulated success webhook).

Post-Purchase:

View historical orders in the user profile.

Leave a 1-to-5 star rating and text review on purchased hats.

B. Administrator Features

Inventory Management (CRUD):

Create new hat listings (upload image URL, set price, define stock).

Update stock levels or edit descriptions.

Delete/Archive out-of-season products.

Order Management:

View a global list of all customer orders.

Update order statuses (e.g., Pending → Processing → Shipped).

User Oversight:

View registered customers and their basic profiles.

4. Granular UI/UX Walkthrough (Screen by Screen)
Screen 1: The Editorial Home Page

Header: Transparent. Left-aligned minimalist hamburger menu. Center serif logo (Crown & Brim). Right-aligned shopping bag icon.

Hero Section: 60% of the screen. Split-screen background (Charcoal/Cream wave). A flagship hat (e.g., a premium Fedora) floating in the center. Large Serif text: "The Formal Collection."

Categories: Horizontal scroll area. Text-based navigation with subtle hover underlines (no clunky boxes).

Featured Grid: 2-column layout. Cards have no borders. Just the floating hat, bold sans-serif price, and a minimal 'heart' icon.

Screen 2: Product Detail Page (PDP) - The Core Experience

Media: The top half is dominated by the hat floating over the contrasting background.

Info: Serif Title, Sans-Serif Price, and small star ratings immediately below.

Interactive Parameters: * Instead of standard dropdowns, use the rounded-square parameter buttons (inspired by your reference image) for: [Brim Style] | [Material] | [Fit Specs].

Tapping these opens a sleek, borderless bottom-sheet or accordion with the details.

Action Bar: A sticky bottom bar (frosted glass effect). Contains a - 1 + quantity stepper and a massive, edge-to-edge Crimson or Cyan "ADD TO CART" button.

Screen 3: Cart & Checkout Flow

The Cart: A clean, vertical list. Each item shows a tiny square thumbnail, name, size, and a minimalist trash-can icon.

The Math: Subtotal, standard shipping fee, and Total clearly aligned.

Checkout UI: A dummy payment form that looks incredibly real. Single-line inputs for Card Number, Expiry, and CVV.

Final CTA: "Place Order • $145.00"

Screen 4: The Admin Dashboard

Vibe: Strictly functional, high-contrast Dark Mode.

Layout: Sidebar navigation (Products, Orders, Users).

Main View: Data tables utilizing Tailwind's grid capabilities. Status badges for orders (e.g., a green pill for "Shipped", yellow for "Pending").

5. Database Entities (PostgreSQL Schema Overview)
Users: Id, GoogleId (nullable), Email, FullName, Role (Admin/Customer), CreatedAt.

Categories: Id, Name, Slug.

Products: Id, CategoryId, Name, Description, Price, StockQuantity, ImageUrl, Material, BrimStyle.

Orders: Id, UserId, TotalAmount, Status (Pending/Shipped), OrderDate.

OrderItems: Id, OrderId, ProductId, Quantity, UnitPrice.

Reviews: Id, UserId, ProductId, Rating (1-5), Comment, CreatedAt.