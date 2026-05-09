# Visual Overhaul Design for Fleet Management System

This document outlines the design choices for the visual overhaul of the Fleet Management System WinForms application, focusing on a professional aesthetic using a Slate Blue and Charcoal color palette, improved typography, and organized layouts.

## 1. Color Palette

The primary color palette will consist of Slate Blue and Charcoal, complemented by a lighter accent color for interactive elements and highlights. This combination aims to convey professionalism, stability, and a modern feel.

| Color Name    | Hex Code   | Usage                                       |
| :------------ | :--------- | :------------------------------------------ |
| **Charcoal**  | `#36454F`  | Primary background, text, strong accents    |
| **Slate Blue**| `#6A5ACD`  | Headers, primary buttons, active states     |
| **Light Gray**| `#F0F0F0`  | Form backgrounds, subtle separators         |
| **Accent Blue**| `#4682B4`  | Interactive elements, highlights, icons     |

## 2. Typography

To enhance readability and give a modern look, a clean sans-serif font will be used throughout the application. Headers will utilize a slightly larger, bolder version of this font.

- **Primary Font**: Segoe UI (or a similar modern sans-serif if Segoe UI is not universally available or preferred for deployment)
- **Header Font Size**: 14pt - 18pt, Bold
- **Label/Text Font Size**: 9pt - 11pt, Regular

## 3. Icons

Icons will be used to visually represent modules and actions, improving user recognition and interface clarity. A consistent style (e.g., flat or outline icons) will be maintained. Icons will be sourced from a readily available library or custom-designed if necessary.

**Suggested Icons for Modules/Actions:**

- **Add Vehicle**: `+` (plus sign) or a car icon with a plus
- **Capture Vehicle Data**: Speedometer, fuel pump, or odometer icon
- **Display Report**: Bar chart, pie chart, or document icon
- **Print**: Printer icon
- **Export**: Download arrow or document with arrow icon
- **Home/Dashboard**: House icon

## 4. Layout and Form Sizing

All forms will be designed to open at a comfortable, large size to prevent a 'squashed' appearance and provide ample space for content. Layouts will be organized using panels, group boxes, and clear spacing to logically separate sections.

- **Default Form Size**: Minimum `800x600` pixels, adjusted as needed for specific content.
- **Headers**: Each form will have a prominent header (e.g., `Label` control) displaying the form's title, styled with the Slate Blue color and primary font.
- **Padding and Margins**: Consistent padding around controls and margins between sections will be applied to create a clean and uncluttered interface.
- **Control Alignment**: Controls will be left-aligned where appropriate, and labels will be consistently positioned relative to their input fields.

## 5. Branding (Footer)

The footer will be updated on each form or module to display the required branding information:

`© Eva Tsatsi, 2026`

This will be implemented as a `Label` control, typically positioned at the bottom-center or bottom-right of each form, using a smaller font size and a subtle color (e.g., a lighter shade of Charcoal).
