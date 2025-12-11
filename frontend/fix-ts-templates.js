const fs = require('fs');
const path = require('path');

const dir = 'C:/Users/ThanhCV/Desktop/Core/frontend/apps/admin-portal/src/app/features';

function walk(d) {
    fs.readdirSync(d).forEach(f => {
        const p = path.join(d, f);
        if (fs.statSync(p).isDirectory()) {
            walk(p);
        } else if (f.endsWith('.ts')) {
            let c = fs.readFileSync(p, 'utf8');
            if (c.includes('p-dropdown')) {
                c = c.replace(/<p-dropdown/g, '<p-select')
                    .replace(/<\/p-dropdown>/g, '</p-select>');
                fs.writeFileSync(p, c);
                console.log('Fixed:', p);
            }
        }
    });
}

walk(dir);
console.log('Done!');
