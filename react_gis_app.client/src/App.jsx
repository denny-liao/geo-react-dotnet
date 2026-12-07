import { useEffect, useState } from 'react';
import { MapContainer, TileLayer, GeoJSON, LayersControl } from 'react-leaflet';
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
    const [villageGeoData, setVillageGeoData] = useState(null);
    const [storeGeoData, setStoreGeoData] = useState(null);

    // 網頁載入時，呼叫寫好的 .NET API
    useEffect(() => {
        Promise.all([
            fetch('/api/villages/kaohsiung').then((res) => res.json()),
            fetch('/api/stores').then((res) => res.json())
        ]).then(([villages, stores]) => {
            setVillageGeoData(villages);
            setStoreGeoData(stores);
        })
        .catch (error => console.error('抓取 GIS 資料失敗:', error));
    }, []);
    const villageStyle = (feature) => {
        const { store711Count = 0, areaKm2 = 0 } = feature.properties;
        return {
            fillColor: getDensityColor(store711Count, areaKm2),
            weight: 1,              // 村里邊界線粗細
            opacity: 1,
            color: '#ffffff',       // 白色邊界線讓區塊更分明
            fillOpacity: 0.62       // 填滿透明度（讓底圖街道名稱隱約透出來）
        };
    };

    return (
        <MapContainer center={[22.9018, 120.5825]} zoom={10} style={{ height: '100vh', width: '100%' }} preferCanvas={true} >
            <TileLayer
                attribution='&copy; <a href="https://openstreetmap.org">OpenStreetMap</a>'
                url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png" />

            <LayersControl position="topright">
                {/* 圖層一：村里邊界 */}
                <LayersControl.Overlay checked name="村里 7-11 數量分布">
                    {villageGeoData && <GeoJSON
                        data={villageGeoData}
                        style={villageStyle}
                        onEachFeature={(feature, layer) => {
                            const { townname, villname, villcode, areaKm2, store711Count } = feature.properties;
                            layer.bindTooltip(`
                              <strong>${townname} ${villname}</strong><br />
                              (${villcode}) <br />
                             面積：${areaKm2}<br />
                            7-11 門市數量：${store711Count}`, { sticky: true });
                            // 滑鼠移入高亮邊框、移出恢復原狀
                            layer.on({
                                mouseover: (e) => {
                                    const target = e.target;
                                        target.setStyle({
                                            weight: 3,
                                            color: '#1e293b',
                                            fillOpacity: 0.85
                                        });
                                        {/* target.bringToFront(); */}
                                    }
                                ,
                                mouseout: (e) => {
                                    const target = e.target;
                                    target.setStyle(villageStyle(feature));
                                },
                            });
                        }}
                    />}
                </LayersControl.Overlay>

                {/* 圖層二：7-11 門市點位 */}
                <LayersControl.Overlay checked name="7-11 門市位置">
                    {storeGeoData && <GeoJSON
                        data={storeGeoData}
                        pointToLayer={(feature, latlng) => {
                            return L.circleMarker(latlng, {
                                radius: 5,
                                fillColor: '#16a34a', // 7-11 橘色系
                                color: '#ffffff',
                                weight: 1.5,
                                fillOpacity: 0.9
                            });
                        }}
                        onEachFeature={(feature, layer) => {
                            const { storeName, address } = feature.properties;
                            layer.bindTooltip(`<b>7-11 ${storeName}</b><br/>${address}`);
                        }}
                        />}
                </LayersControl.Overlay>
            </LayersControl>
        </MapContainer>
    );
}

function getDensityColor(count = 0, areaKm2 = 0) {
    if (!areaKm2 || areaKm2 <= 0 || count === 0) return '#f3f4f6';
    const density = count / areaKm2;

    return density >= 7 ? '#800026' :
        density >= 5 ? '#BD0026' :
            density >= 3 ? '#E31A1C' :
                density >= 1 ? '#FD8D3C' :
                    '#FED976';
}

export default App;
