import { useEffect, useState } from 'react';
import { MapContainer, TileLayer, GeoJSON } from 'react-leaflet';
import 'leaflet/dist/leaflet.css'; // 務必引入 Leaflet 樣式，否則地圖會破圖
import L from 'leaflet';

// 修正 Vite/React 打包時 Leaflet 預設藍色圖釘圖示遺失的問題
import iconUrl from 'leaflet/dist/images/marker-icon.png';
import iconShadow from 'leaflet/dist/images/marker-shadow.png';
let DefaultIcon = L.icon({
    iconUrl: iconUrl,
    shadowUrl: iconShadow,
    iconSize: [25, 41],
    iconAnchor: [12, 41]
});
L.Marker.prototype.options.icon = DefaultIcon;

function App() {
    const [geoData, setGeoData] = useState(null);

    // 網頁載入時，呼叫寫好的 .NET API
    useEffect(() => {
        fetch('/api/villages/kaohsiung')
            .then(response => response.json())
            .then(data => {
                setGeoData(data);
            })
            .catch(error => console.error('抓取 GIS 資料失敗:', error));
    }, []);


    return (
        <MapContainer center={[22.9018, 120.5825]} zoom={10} style={{ height: '100vh', width: '100%' }}>
            {geoData && (
                <GeoJSON
                    data={geoData}
                    style={{ color: '#2563eb', weight: 1, fillOpacity: 0.2 }}
                    onEachFeature={(feature, layer) => {
                        const { townname, villname, villcode } = feature.properties;
                        layer.bindTooltip(`${townname} ${villname} (${villcode})`);
                    }}
                />
            )}
            <TileLayer
                attribution='&copy; <a href="https://openstreetmap.org">OpenStreetMap</a>'
                url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png" />
        </MapContainer>
    );
}

export default App;
