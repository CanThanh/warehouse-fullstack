export interface MenuItem {
    label: string;
    icon: string;
    route: string;
    section?: string;
    children?: MenuItem[];
}
