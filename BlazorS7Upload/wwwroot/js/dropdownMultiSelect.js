const openDropdowns = new Map();

function positionDropdown(state) {
    const { button, panel } = state;
    if (!button.isConnected || !panel.isConnected) {
        return;
    }

    const rect = button.getBoundingClientRect();
    const viewportPadding = 8;
    const gap = 4;
    const width = Math.min(
        Math.max(rect.width, 224),
        window.innerWidth - viewportPadding * 2
    );

    panel.style.width = `${width}px`;

    const panelHeight = Math.min(panel.scrollHeight, 256);
    const roomBelow = window.innerHeight - rect.bottom;
    const placeAbove = roomBelow < panelHeight + gap && rect.top > roomBelow;
    const top = placeAbove
        ? Math.max(viewportPadding, rect.top - panelHeight - gap)
        : Math.min(
            window.innerHeight - panelHeight - viewportPadding,
            rect.bottom + gap
        );
    const left = Math.max(
        viewportPadding,
        Math.min(rect.left, window.innerWidth - width - viewportPadding)
    );

    panel.style.top = `${top}px`;
    panel.style.left = `${left}px`;
}

export function open(buttonId, panelId, dotNetReference) {
    close(buttonId);

    const button = document.getElementById(buttonId);
    const panel = document.getElementById(panelId);
    if (!button || !panel) {
        return;
    }

    const state = { button, panel, dotNetReference };
    state.onOutsidePointer = event => {
        if (!button.contains(event.target) && !panel.contains(event.target)) {
            close(buttonId);
            dotNetReference.invokeMethodAsync("CloseFromOutside");
        }
    };
    state.onViewportChange = () => positionDropdown(state);

    document.addEventListener("pointerdown", state.onOutsidePointer, true);
    window.addEventListener("resize", state.onViewportChange);
    window.addEventListener("scroll", state.onViewportChange, true);
    openDropdowns.set(buttonId, state);
    positionDropdown(state);
}

export function close(buttonId) {
    const state = openDropdowns.get(buttonId);
    if (!state) {
        return;
    }

    document.removeEventListener("pointerdown", state.onOutsidePointer, true);
    window.removeEventListener("resize", state.onViewportChange);
    window.removeEventListener("scroll", state.onViewportChange, true);
    openDropdowns.delete(buttonId);
}
