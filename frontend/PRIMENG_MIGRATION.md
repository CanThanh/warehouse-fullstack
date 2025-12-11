# Migration from Storybook to PrimeNG

## ✅ Completed

### 1. Removed Storybook
- Uninstalled Storybook dependencies
- Removed Storybook scripts from `package.json`

### 2. Installed PrimeNG
```bash
npm install primeng primeicons
```

**Packages installed:**
- `primeng` - PrimeNG UI component library
- `primeicons` - PrimeNG icon library

### 3. Configured PrimeNG

**[app.config.ts](file:///C:/Users/ThanhCV/Desktop/Core/frontend/apps/admin-portal/src/app/app.config.ts)**:
```typescript
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';

providers: [
  provideAnimationsAsync(),  // Required for PrimeNG animations
  // ...
]
```

**[styles.css](file:///C:/Users/ThanhCV/Desktop/Core/frontend/apps/admin-portal/src/styles.css)**:
```css
/* PrimeNG Theme */
@import 'primeng/resources/themes/lara-light-blue/theme.css';
@import 'primeng/resources/primeng.css';
@import 'primeicons/primeicons.css';
```

## 📦 Available PrimeNG Components

You can now use any PrimeNG components:

### Data Display
- `p-table` - Advanced data table
- `p-dataView` - Data view with layout options
- `p-card` - Card container
- `p-panel` - Collapsible panel

### Form Components
- `p-inputText` - Text input
- `p-dropdown` - Dropdown select
- `p-calendar` - Date picker
- `p-checkbox` - Checkbox
- `p-button` - Button

### Overlay
- `p-dialog` - Modal dialog
- `p-toast` - Toast notifications
- `p-confirmDialog` - Confirmation dialog

### Navigation
- `p-menu` - Menu
- `p-menubar` - Menu bar
- `p-breadcrumb` - Breadcrumb
- `p-paginator` - Pagination

## 🎨 Theme

Currently using: **Lara Light Blue**

To change theme, update in `styles.css`:
```css
@import 'primeng/resources/themes/[theme-name]/theme.css';
```

Available themes:
- `lara-light-blue` (current)
- `lara-dark-blue`
- `md-light-indigo`
- `bootstrap4-light-blue`
- And many more...

## 📚 Documentation

- **PrimeNG Docs**: https://primeng.org/
- **Components**: https://primeng.org/components
- **Themes**: https://primeng.org/theming

## 🚀 Next Steps

Update components to use PrimeNG:
1. Replace custom tables with `p-table`
2. Use `p-button` for buttons
3. Use `p-dialog` for modals
4. Use `p-toast` for notifications
5. Use `p-card` for card layouts

## Example Usage

```typescript
import { Component } from '@angular/core';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-users-list',
  standalone: true,
  imports: [TableModule, ButtonModule],
  template: `
    <p-table [value]="users">
      <ng-template pTemplate="header">
        <tr>
          <th>Name</th>
          <th>Email</th>
        </tr>
      </ng-template>
      <ng-template pTemplate="body" let-user>
        <tr>
          <td>{{ user.name }}</td>
          <td>{{ user.email }}</td>
        </tr>
      </ng-template>
    </p-table>
  `
})
export class UsersListComponent {
  users = [];
}
```
