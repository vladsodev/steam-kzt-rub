import { definePlugin, Field } from 'millennium'
import { useState, useEffect } from 'react'

function Settings() {
    const [label, setLabel] = useState('Загружаем курс ЦБ РФ…')
    useEffect(() => {
        backend.getKztRate().then(result => {
            const [date, rate] = result.split('|')
            setLabel(rate ? '100 ₸ ≈ ' + (Number(rate)*100).toLocaleString('ru-RU') + ' ₽ · ЦБ РФ на ' + date : 'Курс ЦБ РФ недоступен')
        }).catch(() => setLabel('Не удалось получить курс'))
    }, [])
    return <Field label={label} />
}

export default definePlugin(() => ({
    title: 'Тенге в рублях',
    icon: <span>₽</span>,
    content: <Settings />
}))
