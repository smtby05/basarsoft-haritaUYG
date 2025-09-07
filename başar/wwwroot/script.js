// --- API URL'lerini Ayarla ---
// DİKKAT: Buradaki port numarasını kendi projenin URL'sindekiyle değiştir!
const BASE_URL = 'https://localhost:7009/api';
const pointApiUrl = `${BASE_URL}/Point`;
const lineApiUrl = `${BASE_URL}/LineString`;
const polygonApiUrl = `${BASE_URL}/Polygon`;

// --- OpenLayers Temel Bileşenleri ---
const wktFormat = new ol.format.WKT();

document.addEventListener('DOMContentLoaded', function () {

    // --- Değişkenler ---
    let map, drawInteraction, modifyInteraction, selectInteraction;
    let allFeatures = [];
    const mainControlButtons = ['drawPointBtn', 'drawLineBtn', 'drawPolygonBtn', 'modifyBtn', 'deleteBtn', 'addSquareBtn', 'addCircleBtn', 'showListBtn'];

    // --- Elementleri Alma ---
    const popupContainer = document.getElementById('popup');
    const popupContent = document.getElementById('popup-content');
    const popupCloser = document.getElementById('popup-closer');
    const listModal = document.getElementById("featureModal");
    const addModal = document.getElementById("addFeatureModal");
    const cancelBtn = document.getElementById('cancelBtn');
    const sizeInputContainer = document.getElementById('size-input-container');
    const sizeLabel = document.getElementById('size-label');
    const sizeInput = document.getElementById('featureSize');

    // --- Katmanlar ve Kümeleme (Clustering) ---
    const pointSource = new ol.source.Vector();
    const clusterSource = new ol.source.Cluster({ distance: 50, minDistance: 20, source: pointSource });
    const lineSource = new ol.source.Vector();
    const polygonSource = new ol.source.Vector();
    const styleCache = {};
    const clusterLayer = new ol.layer.Vector({
        source: clusterSource,
        style: function (feature) {
            const size = feature.get('features').length;
            if (size === 1) {
                return new ol.style.Style({ image: new ol.style.Circle({ radius: 7, fill: new ol.style.Fill({ color: '#dc3545' }), stroke: new ol.style.Stroke({ color: 'white', width: 2 }) }) });
            }
            let style = styleCache[size];
            if (!style) {
                style = new ol.style.Style({
                    image: new ol.style.Circle({ radius: 12 + size, stroke: new ol.style.Stroke({ color: '#fff' }), fill: new ol.style.Fill({ color: '#007bff' }) }),
                    text: new ol.style.Text({ text: size.toString(), fill: new ol.style.Fill({ color: '#fff' }) }),
                });
                styleCache[size] = style;
            }
            return style;
        },
    });
    const lineLayer = new ol.layer.Vector({ source: lineSource, style: new ol.style.Style({ stroke: new ol.style.Stroke({ color: '#fd7e14', width: 3 }) }) });
    const polygonLayer = new ol.layer.Vector({ source: polygonSource, style: new ol.style.Style({ stroke: new ol.style.Stroke({ color: '#20c997', width: 3 }), fill: new ol.style.Fill({ color: 'rgba(32, 201, 151, 0.2)' }) }) });
    const popupOverlay = new ol.Overlay({ element: popupContainer, autoPan: { animation: { duration: 250 } } });

    // --- Harita Kurulumu ---
    map = new ol.Map({
        target: 'map',
        layers: [new ol.layer.Tile({ source: new ol.source.OSM() }), polygonLayer, lineLayer, clusterLayer],
        overlays: [popupOverlay],
        view: new ol.View({ center: ol.proj.fromLonLat([35, 39]), zoom: 6 })
    });

    // --- Yardımcı Fonksiyonlar ---
    function getSourceByType(type) {
        if (type === 'Point') return pointSource;
        if (type === 'LineString') return lineSource;
        if (type === 'Polygon') return polygonSource;
    }
    function getApiUrlByType(type) {
        if (type === 'Point') return pointApiUrl;
        if (type === 'LineString') return lineApiUrl;
        if (type === 'Polygon') return polygonApiUrl;
    }

    // --- Etkileşim (Interaction) Yönetimi ---
    function updateButtonVisibility(isInteracting) {
        mainControlButtons.forEach(id => {
            const btn = document.getElementById(id);
            if (btn) btn.style.display = isInteracting ? 'none' : 'inline-block';
        });
        if (cancelBtn) cancelBtn.style.display = isInteracting ? 'inline-block' : 'none';
    }

    function clearInteractions() {
        if (drawInteraction) map.removeInteraction(drawInteraction);
        if (modifyInteraction) map.removeInteraction(modifyInteraction);
        if (selectInteraction) map.removeInteraction(selectInteraction);
        document.querySelectorAll('.top-controls button.active').forEach(b => b.classList.remove('active'));
        updateButtonVisibility(false);
    }

    function toggleInteraction(type, drawType = null) {
        clearInteractions();
        updateButtonVisibility(true);
        let btn;
        if (type === 'draw') {
            btn = document.getElementById(`draw${drawType}Btn`);
            drawInteraction = new ol.interaction.Draw({ source: getSourceByType(drawType), type: drawType });
            map.addInteraction(drawInteraction);
            drawInteraction.on('drawend', handleDrawEnd);
        } else if (type === 'modify') {
            btn = document.getElementById('modifyBtn');
            selectInteraction = new ol.interaction.Select({ layers: [clusterLayer, lineLayer, polygonLayer] });
            map.addInteraction(selectInteraction);
            modifyInteraction = new ol.interaction.Modify({ features: selectInteraction.getFeatures() });
            map.addInteraction(modifyInteraction);
            modifyInteraction.on('modifyend', handleModifyEnd);
        }
        // YENİ EKLENEN BLOK
        else if (type === 'delete') {
            btn = document.getElementById('deleteBtn');
            selectInteraction = new ol.interaction.Select({ layers: [clusterLayer, lineLayer, polygonLayer] });
            map.addInteraction(selectInteraction);
            selectInteraction.on('select', handleDeleteSelect);
        }
        if (btn) btn.classList.add('active');
    }

    // YENİ EKLENEN FONKSİYON
    function handleDeleteSelect(e) {
        // Bir feature seçilip seçilmediğini kontrol et
        if (e.selected.length > 0) {
            let featureToDelete = e.selected[0];

            // Eğer bir cluster'a tıklandıysa, içindeki tek feature'ı al
            if (featureToDelete.get('features') && featureToDelete.get('features').length === 1) {
                featureToDelete = featureToDelete.get('features')[0];
            } else if (featureToDelete.get('features') && featureToDelete.get('features').length > 1) {
                // Eğer kalabalık bir cluster ise silme işlemi yapma, kullanıcıyı uyar
                alert("Lütfen haritaya yakınlaşarak tek bir obje seçin.");
                selectInteraction.getFeatures().clear(); // Seçimi temizle
                return;
            }

            const props = featureToDelete.getProperties();

            // ID ve Tipi olan bir feature ise silme işlemini başlat
            if (props.id && props.type) {
                deleteFeature(props.type, props.id);
            }

            // Silme işleminden sonra moddan çık
            clearInteractions();
        }
    }
    

    // --- Olay Yöneticileri ---
    map.on('singleclick', function (evt) {
        if (drawInteraction || selectInteraction) return;
        popupOverlay.setPosition(undefined);

        let clickedFeature = null;
        map.forEachFeatureAtPixel(evt.pixel, (feature, layer) => {
            if (layer === clusterLayer) {
                const clusterFeatures = feature.get('features');
                if (clusterFeatures.length > 1) {
                    const extent = ol.extent.createEmpty();
                    clusterFeatures.forEach(f => ol.extent.extend(extent, f.getGeometry().getExtent()));
                    map.getView().fit(extent, { duration: 500, padding: [50, 50, 50, 50], maxZoom: map.getView().getZoom() + 2 });
                    clickedFeature = "cluster";
                } else if (clusterFeatures.length === 1) {
                    clickedFeature = clusterFeatures[0];
                }
            } else {
                clickedFeature = feature;
            }
            return true;
        } );

        if (clickedFeature && clickedFeature !== "cluster" && clickedFeature.getProperties().id) {
            const props = clickedFeature.getProperties();
            const coord = (props.type === 'Point') ? clickedFeature.getGeometry().getCoordinates() : evt.coordinate;
            const info = `<b>ID:</b> ${props.id}<br><b>İsim:</b> ${props.name || '-'}<br><b>Tür:</b> ${props.type}`;
            popupContent.innerHTML = info + `<br><button onclick="window.deleteFeature('${props.type}', ${props.id})">Sil</button>`;
            popupOverlay.setPosition(coord);
        }
    });

    map.on('pointermove', function (e) { map.getTargetElement().style.cursor = map.hasFeatureAtPixel(e.pixel) ? 'pointer' : ''; });

    function handleDrawEnd(e) {
        clearInteractions(); // Çizim bitince tüm etkileşimleri temizle

        const geometry = e.feature.getGeometry();
        const type = geometry.getType();
        const wktString = wktFormat.writeGeometry(geometry.clone().transform('EPSG:3857', 'EPSG:4326'));

        openAddModal({
            type: type,
            wkt: wktString
        });
    }

    // YENİ: Hem manuel çizim hem hazır şekil için ortak modal açma ve kaydetme fonksiyonu
    function openAddModal(options) {
        const { type, wkt, center, isPredefined, shapeType } = options;

        document.getElementById("featureWkt").value = wkt || "";
        document.getElementById("featureName").value = "";
        document.getElementById("modalTitle").innerText = `Yeni ${type || shapeType} Ekle`;

        // Eğer hazır şekil ekleniyorsa, boyut alanını göster
        if (isPredefined) {
            sizeInputContainer.style.display = 'block';
            sizeLabel.innerText = shapeType === 'Circle' ? 'Yarıçap (km):' : 'Kenar Uzunluğu (km):';
        } else {
            sizeInputContainer.style.display = 'none';
        }

        addModal.style.display = "block";

        // Form gönderme olayını burada yeniden tanımla
        document.getElementById("addFeatureForm").onsubmit = function (event) {
            event.preventDefault();
            const name = document.getElementById("featureName").value || `İsimsiz ${type || shapeType}`;
            let finalWkt = wkt;
            let finalApiUrl = getApiUrlByType(type);

            // Eğer hazır şekil ise, WKT'yi burada oluştur
            if (isPredefined) {
                const sizeInKm = parseFloat(sizeInput.value) || 50;
                const sizeInMeters = sizeInKm * 1000;
                let geometry;
                if (shapeType === 'Square') {
                    const dx = sizeInMeters / 2, dy = sizeInMeters / 2;
                    const coords = [[[center[0] - dx, center[1] - dy], [center[0] + dx, center[1] - dy], [center[0] + dx, center[1] + dy], [center[0] - dx, center[1] + dy], [center[0] - dx, center[1] - dy]]];
                    geometry = new ol.geom.Polygon(coords);
                } else if (shapeType === 'Circle') {
                    geometry = ol.geom.Polygon.fromCircle(new ol.geom.Circle(center, sizeInMeters), 64);
                }
                finalWkt = wktFormat.writeGeometry(geometry.clone().transform('EPSG:3857', 'EPSG:4326'));
                finalApiUrl = polygonApiUrl; // Hazır şekiller her zaman poligondur
            }

            const data = { name, wkt: finalWkt };
            saveData(finalApiUrl, data, loadAllData);
            addModal.style.display = "none";
        };
    }

    function handleModifyEnd(e) {
        const feature = e.features.getArray()[0];
        if (!feature) return;
        const props = feature.getProperties();
        const newWkt = wktFormat.writeGeometry(feature.getGeometry().clone().transform('EPSG:3857', 'EPSG:4326'));
        const apiUrl = getApiUrlByType(props.type);
        const data = { id: props.id, name: props.name, wkt: newWkt };
        fetch(`${apiUrl}/${props.id}`, {
            method: 'PUT',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(data)
        }).then(res => res.json()).then(apiRes => {
            if (!apiRes.isSuccess) { alert("Güncellenirken hata oluştu."); }
            loadAllData();
        });
    }

    function addPredefinedShape(shapeType) {
        clearInteractions();
        updateButtonVisibility(true);
        map.getTargetElement().style.cursor = 'crosshair';

        // Haritaya sadece bir kerelik tıklama olayı ekle
        map.once('click', function (evt) {
            map.getTargetElement().style.cursor = ''; // İmleci normale döndür

            // Tıklama modunu iptal et ama butonları gösterme, çünkü modal açılacak
            if (drawInteraction) map.removeInteraction(drawInteraction);
            if (modifyInteraction) map.removeInteraction(modifyInteraction);
            if (selectInteraction) map.removeInteraction(selectInteraction);

            openAddModal({
                center: evt.coordinate, // Tıklanan koordinat (EPSG:3857)
                isPredefined: true,
                shapeType: shapeType
            });
        });
    }

    // --- VERİ İŞLEMLERİ (CRUD) ---
    function saveData(apiUrl, data, callback) {
        fetch(apiUrl, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) })
            .then(res => res.json()).then(apiRes => { if (apiRes.isSuccess) { callback(); } else { alert("Hata: " + apiRes.message); } });
    }

    window.deleteFeature = function (type, id) {
        if (!confirm(`${type} (ID: ${id}) silinecek. Emin misiniz?`)) return;
        const apiUrl = getApiUrlByType(type);
        fetch(`${apiUrl}/${id}`, { method: 'DELETE' }).then(res => { if (res.ok) { popupOverlay.setPosition(undefined); loadAllData(); } else { alert("Silinirken hata oluştu."); } });
    }

    async function loadAllData() {
        const responses = await Promise.all([fetch(pointApiUrl).then(res => res.json()), fetch(lineApiUrl).then(res => res.json()), fetch(polygonApiUrl).then(res => res.json())]);
        allFeatures = [];
        pointSource.clear(); lineSource.clear(); polygonSource.clear();
        responses.forEach((res, index) => {
            if (res && res.isSuccess) {
                const type = index === 0 ? 'Point' : (index === 1 ? 'LineString' : 'Polygon');
                const source = getSourceByType(type);
                if (res.data) {
                    const features = res.data.map(item => {
                        try {
                            const feature = wktFormat.readFeature(item.wkt, { dataProjection: 'EPSG:4326', featureProjection: 'EPSG:3857' });
                            feature.setProperties({ id: item.id, name: item.name, type: type });
                            allFeatures.push({ ...item, type });
                            return feature;
                        } catch (e) {
                            console.error("Hatalı WKT verisi:", item);
                            return null;
                        }
                    }).filter(f => f !== null);
                    source.addFeatures(features);
                }
            }
        });
        renderFeatureList();
    }

    function renderFeatureList(filter = "") {
        const tableBody = document.getElementById("featureTableBody");
        tableBody.innerHTML = "";
        const lowerCaseFilter = filter.toLowerCase();
        const filtered = allFeatures.filter(f => (f.name && f.name.toLowerCase().includes(lowerCaseFilter)) || f.type.toLowerCase().includes(lowerCaseFilter));
        filtered.forEach(feature => {
            let row = tableBody.insertRow();
            row.innerHTML = `<td>${feature.id}</td><td>${feature.name || '-'}</td><td>${feature.type}</td><td><button class="action-btn" onclick="window.goToFeature('${feature.wkt}')">Git</button></td>`;
        });
    }

    window.goToFeature = function (wktString) {
        const feature = wktFormat.readFeature(wktString, { dataProjection: 'EPSG:4326', featureProjection: 'EPSG:3857' });
        map.getView().fit(feature.getGeometry().getExtent(), { duration: 1000, maxZoom: 16, padding: [100, 100, 100, 100] });
        listModal.style.display = "none";
    }

    // --- Buton ve Modal Olaylarını Bağlama ---
    document.getElementById('drawPointBtn').onclick = () => toggleInteraction('draw', 'Point');
    document.getElementById('drawLineBtn').onclick = () => toggleInteraction('draw', 'LineString');
    document.getElementById('drawPolygonBtn').onclick = () => toggleInteraction('draw', 'Polygon');
    document.getElementById('modifyBtn').onclick = () => toggleInteraction('modify');
    document.getElementById('deleteBtn').onclick = () => toggleInteraction('delete');

    document.getElementById('addSquareBtn').onclick = () => addPredefinedShape('Square');
    document.getElementById('addCircleBtn').onclick = () => addPredefinedShape('Circle');
    cancelBtn.onclick = () => clearInteractions();
    popupCloser.onclick = () => { popupOverlay.setPosition(undefined); popupCloser.blur(); return false; };
    document.getElementById("showListBtn").onclick = () => { listModal.style.display = "block"; renderFeatureList(); };
    document.getElementById("closeListModal").onclick = () => listModal.style.display = "none";
    document.getElementById("closeAddModal").onclick = () => addModal.style.display = "none";
    document.getElementById("filterInput").onkeyup = (e) => renderFeatureList(e.target.value);

    // --- Sayfa Yüklendiğinde Başlangıç ---
    loadAllData();
});