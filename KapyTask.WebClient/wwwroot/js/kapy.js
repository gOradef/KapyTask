window.kapy = {
    saveToken: t => sessionStorage.setItem('auth', t),
    loadToken: () => sessionStorage.getItem('auth'),
    clearToken: () => sessionStorage.removeItem('auth'),
    downloadFile: async (name, streamRef) => {
        const buf = await streamRef.arrayBuffer();
        const url = URL.createObjectURL(new Blob([buf]));
        const a = document.createElement('a');
        a.href = url; a.download = name || 'file';
        document.body.appendChild(a); a.click(); a.remove();
        setTimeout(() => URL.revokeObjectURL(url), 10000);
    }
};