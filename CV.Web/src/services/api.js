const BASE = '/api'

async function fetchJson(url) {
    const res = await fetch(url)
    if (!res.ok) throw new Error('Erreur API : ' + res.status)
    return res.json()
}

export const experienceApi = {
    getAll: function () { return fetchJson(BASE + '/experiences') },
    getByCategory: function (cat) { return fetchJson(BASE + '/experiences/category/' + cat) },
}

export const projectApi = {
    getAll: function () { return fetchJson(BASE + '/projects') },
    getByCategory: function (cat) { return fetchJson(BASE + '/projects/category/' + cat) },
}

export const skillApi = {
    getAll: function () { return fetchJson(BASE + '/skills') },
}

export const educationApi = {
    getAll: function () { return fetchJson(BASE + '/educations') },
}