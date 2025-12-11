import { Injectable, signal } from '@angular/core';
import { Menu } from '@frontend/shared/models';

@Injectable({
    providedIn: 'root'
})
export class MenuStateService {
    private menuSignal = signal<Menu[]>([]);

    readonly menu = this.menuSignal.asReadonly();

    setMenu(menu: Menu[]): void {
        this.menuSignal.set(menu);
    }

    clearMenu(): void {
        this.menuSignal.set([]);
    }
}
