import { useEffect, useState } from 'react';
import { MapContainer, TileLayer, Marker, Popup } from 'react-leaflet';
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
    const [locations, setLocations] = useState([]);

    // 網頁載入時，呼叫寫好的 .NET API (/api/gis)
    useEffect(() => {
        fetch('/api/gis')
            .then(response => response.json())
            .then(data => {
                setLocations(data);
            })
            .catch(error => console.error('抓取 GIS 資料失敗:', error));
    }, []);

    // 地圖預設中心點：[緯度, 經度]
    const centerPosition = [22.6450, 120.3100];

    return (
        <div style={{ width: '100vw', height: '100vh', margin: 0, padding: 0 }}>
            <MapContainer
                center={centerPosition}
                zoom={14}
                style={{ width: '100%', height: '100%' }}
            >
                {/* 載入免費的 OpenStreetMap 地圖底圖 */}
                <TileLayer
                    attribution='&copy; <a href="https://openstreetmap.org">OpenStreetMap</a>'
                    url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
                />

                {/* 將後端傳來的座標點，一個個畫成地圖上的圖釘 */}
                {locations.map((loc) => (
                    <Marker key={loc.id} position={[loc.lat, loc.lng]}>
                        <Popup>
                            <strong>{loc.name}</strong><br />
                            類別：{loc.category}<br />
                            座標：{loc.lat}, {loc.lng}
                        </Popup>
                    </Marker>
                ))}
            </MapContainer>
        </div>
    );
}

export default App;
